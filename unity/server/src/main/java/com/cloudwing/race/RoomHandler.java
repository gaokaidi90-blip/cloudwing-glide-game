package com.cloudwing.race.room;

import io.netty.channel.ChannelHandlerContext;
import io.netty.channel.SimpleChannelInboundHandler;

import com.cloudwing.race.proto.RaceProto;

/**
 * 房间消息处理器：处理客户端加入/离开/输入上报。
 * 服务端权威：忽略客户端上报的位置，只接受输入量（tilt/pitch/flap），
 * 由服务端物理引擎计算权威状态后下发。
 */
public class RoomHandler extends SimpleChannelInboundHandler<RaceProto> {

    private final RaceRoomManager roomManager;
    private long playerId;
    private String roomId;

    public RoomHandler(RaceRoomManager roomManager) {
        this.roomManager = roomManager;
    }

    @Override
    public void channelActive(ChannelHandlerContext ctx) {
        // 客户端连上，等待 RoomJoin
    }

    @Override
    protected void channelRead0(ChannelHandlerContext ctx, RaceProto msg) {
        // 根据消息类型分发
        // 骨架：实际按 msg 的 message type 路由
        // - RoomJoin → roomManager.joinRoom(playerId, roomId)
        // - InputFrame → 更新玩家输入量（服务端权威，不直接信任位置）
        // - RoomLeave → roomManager.leaveRoom(playerId)
    }

    @Override
    public void channelInactive(ChannelHandlerContext ctx) {
        // 断线：记录时刻，60 秒内可重连
        if (playerId != 0) {
            roomManager.leaveRoom(playerId);
        }
    }

    @Override
    public void exceptionCaught(ChannelHandlerContext ctx, Throwable cause) {
        cause.printStackTrace();
        ctx.close();
    }
}
