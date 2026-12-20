# 云翼滑翔 · Netty 竞速服务端

8 人联网竞速服务器：Netty 4.1.x + MySQL 8.0 + JDK 17。
服务端权威状态同步，不做帧同步。20Hz tick 下发所有玩家状态。

## 启动

```bash
cd unity/server
mvn clean package
java -jar target/race-server-1.0.0.jar 9090
```

## 目录结构

```
src/main/
├── proto/race.proto              # Protobuf 帧协议定义
├── java/com/cloudwing/race/
│   ├── RaceRoomServer.java       # 服务器入口（Netty bootstrap + 20Hz tick）
│   ├── RaceRoomManager.java      # 房间管理器
│   ├── RaceRoom.java             # 单房间（8 人，服务端权威）
│   ├── RoomHandler.java          # Netty 通道处理器
│   └── db/DatabaseManager.java   # MySQL 结算写入（竞速记录/关卡进度/兑换扣币）
└── resources/                    # 配置文件
```

## 架构

```
客户端 (Unity)                    服务端 (Netty)
    │                                 │
    │── InputFrame (tilt/pitch) ──────▶│  只接受输入量
    │                                 │  服务端物理引擎计算权威状态
    │◀── Frame (所有玩家位置/速度) ───│  20Hz 下发
    │                                 │
    │  60fps 插值渲染                  │  航点/光点服务端权威判定
    │                                 │
    │                                 │── 结算写入 MySQL
    │                                 │    t_race_record (finish_rank)
    │                                 │    t_level_progress
    │                                 │    t_wallet + t_wallet_ledger
```

## 关键设计

- **服务端权威**：客户端上报的 InputFrame 只含 tilt/pitch/flap，位置/速度/翼力全部由服务端计算
- **确定性种子**：8 人使用相同 seed 生成气流布局，各端一致
- **断线重连**：60 秒内可重连，超时按 DNF 处理
- **结算**：服务端计算评级 S/A/B/C，写入 t_race_record（finish_rank，非 rank）
- **兑换**：事务 + 行锁（SELECT FOR UPDATE），幂等键防重复扣币

## 环境变量

| 变量 | 默认值 | 说明 |
|---|---|---|
| MYSQL_HOST | localhost | MySQL 地址 |
| MYSQL_PORT | 3306 | MySQL 端口 |
| MYSQL_DB | cloudwing | 数据库名 |
| MYSQL_USER | root | 数据库用户 |
| MYSQL_PASS | changeme | 数据库密码 |
| SERVER_PORT | 9090 | 服务端端口 |
