package com.cloudwing.race.room;

import java.util.*;
import java.util.concurrent.ConcurrentHashMap;

/**
 * 单个竞速房间：8 人，服务端权威状态同步。
 * 气流布局由同一随机种子确定性生成，各端一致，对局公平。
 * 位置同步：每 tick 下发 Vector3 位置 + Quaternion 朝向 + float 速度。
 * 翼力与高度：服务端权威计算，客户端仅做展示。
 * 航点与光点：服务端权威判定，客户端只做视觉反馈。
 */
public class RaceRoom {

    private final String roomId;
    private final Map<Long, PlayerState> players = new ConcurrentHashMap<>();
    private final Map<Long, Long> disconnectTimes = new ConcurrentHashMap<>(); // playerId → 断线时刻
    private long seed;
    private boolean racing = false;
    private long raceStartTime;

    public static final int MAX_PLAYERS = 8;
    public static final long RECONNECT_WINDOW_MS = 60_000; // 60 秒重连窗口

    public RaceRoom(String roomId) {
        this.roomId = roomId;
    }

    public void addPlayer(long playerId) {
        if (players.size() >= MAX_PLAYERS) return;
        players.put(playerId, new PlayerState(playerId));
        // 第一个玩家加入时生成种子
        if (players.size() == 1) {
            this.seed = new Random().nextLong();
        }
    }

    public void removePlayer(long playerId) {
        players.remove(playerId);
        disconnectTimes.remove(playerId);
    }

    public void startRace() {
        this.racing = true;
        this.raceStartTime = System.currentTimeMillis();
    }

    public void tick(long tick) {
        if (!racing) return;

        // 服务端权威：更新每个玩家的位置/速度/翼力
        for (var player : players.values()) {
            player.tick();
        }

        // 完赛判定：超过时限仍未通过全部检查点 → DNF
        long elapsed = System.currentTimeMillis() - raceStartTime;
        for (var player : players.values()) {
            if (elapsed > 300_000 && !player.isFinished) { // 5 分钟上限
         player.dnf = true;
            }
        }
    }

    public void broadcast(byte[] frameData) {
        // 实际实现：遍历房间内所有 Channel 发送 frameData
    }

    public int getPlayerCount() { return players.size(); }

    public Collection<PlayerState> getPlayers() { return players.values(); }

    public long getSeed() { return seed; }

    public boolean isRacing() { return racing; }

    /** 玩家状态：服务端权威维护 */
    public static class PlayerState {
        public final long playerId;
        public float x, y, z;       // 位置
        public float rotX, rotY, rotZ, rotW; // 朝向
        public float speed;
        public float wingForce = 100f;
        public float altitude = 500f;
        public int score;
        public int finishRank;     // 0 = 未完赛
        public boolean dnf;
        public boolean isFinished;

        public PlayerState(long playerId) {
            this.playerId = playerId;
        }

        public void tick() {
            // 服务端权威物理更新（简化：实际由物理引擎驱动）
            altitude = Math.max(0, altitude - 0.5f); // 重力下降
            wingForce = Math.max(0, wingForce - 0.1f); // 翼力消耗
        }
    }
}
