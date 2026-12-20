package com.cloudwing.race;

import io.netty.bootstrap.ServerBootstrap;
import io.netty.channel.*;
import io.netty.channel.nio.NioEventLoopGroup;
import io.netty.channel.socket.SocketChannel;
import io.netty.channel.socket.nio.NioServerSocketChannel;
import io.netty.handler.codec.LengthFieldBasedFrameDecoder;
import io.netty.handler.codec.LengthFieldPrepender;
import io.netty.handler.codec.protobuf.ProtobufDecoder;
import io.netty.handler.codec.protobuf.ProtobufEncoder;

import com.cloudwing.race.room.RaceRoomManager;
import com.cloudwing.race.room.RoomHandler;

/**
 * 房间制竞速服务器：Netty 4.1.x + JDK 17。
 * 服务端权威状态同步：位置/翼力/航点判定全部由服务端计算，客户端只做插值。
 * 服务端 tick rate 20Hz（50ms），客户端按 60fps 插值渲染。
 * 8 人使用相同随机种子确定性生成气流布局，保证公平。
 */
public class RaceRoomServer {

    private final EventLoopGroup bossGroup = new NioEventLoopGroup(1);
    private final EventLoopGroup workerGroup = new NioEventLoopGroup();
    private final RaceRoomManager roomManager = new RaceRoomManager();
    private Channel serverChannel;

    public void start(int port) throws InterruptedException {
        ServerBootstrap b = new ServerBootstrap();
        b.group(bossGroup, workerGroup)
         .channel(NioServerSocketChannel.class)
         .option(ChannelOption.SO_BACKLOG, 128)
         .childOption(ChannelOption.TCP_NODELAY, true)
         .childHandler(new ChannelInitializer<SocketChannel>() {
             @Override
             protected void initChannel(SocketChannel ch) {
                 ch.pipeline()
                   // 入站：先按 4 字节长度字段切帧，再做 Protobuf 解码
                   .addLast(new LengthFieldBasedFrameDecoder(64 * 1024, 0, 4, 0, 4))
                   .addLast(new ProtobufDecoder(RaceProto.Frame.getDefaultInstance()))
                   // 出站按 tail→head 方向执行：先序列化，再补长度字段
                   .addLast(new LengthFieldPrepender(4))
                   .addLast(new ProtobufEncoder())
                   .addLast(new RoomHandler(roomManager));
             }
         });
        serverChannel = b.bind(port).sync().channel();
        System.out.println("RaceRoomServer started on port " + port);

        // 启动 20Hz tick 循环
        startTickLoop();
    }

    private void startTickLoop() {
        new Thread(() -> {
            var ticker = new java.util.concurrent.atomic.AtomicLong(0);
            while (true) {
                long tick = ticker.incrementAndGet();
                roomManager.tickAllRooms(tick);
                try { Thread.sleep(50); } catch (InterruptedException e) { break; } // 50ms = 20Hz
            }
        }, "race-tick").start();
    }

    public void shutdown() throws InterruptedException {
        if (serverChannel != null) serverChannel.close().sync();
        bossGroup.shutdownGracefully();
        workerGroup.shutdownGracefully();
    }

    public static void main(String[] args) throws Exception {
        int port = args.length > 0 ? Integer.parseInt(args[0]) : 9090;
        new RaceRoomServer().start(port);
    }
}
