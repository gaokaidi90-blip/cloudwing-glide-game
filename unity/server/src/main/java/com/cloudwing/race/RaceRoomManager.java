package com.cloudwing.race.room;

import java.util.*;
import java.util.concurrent.ConcurrentHashMap;

/**
 * 房间管理器：管理所有竞速房间，每 tick 下发所有玩家状态。
 * 8 人竞速，无碰撞，仅有尾流干扰；先到终点者获胜。
 * 断线 60 秒内可重连，超时按未完赛（DNF）处理。
 */
public class RaceRoomManager {

    private final Map<String, RaceRoom> rooms = new ConcurrentHashMap<>();
    private final Map<Long, String> playerRoomMap = new ConcurrentHashMap<>(); // playerId → roomId

    public RaceRoom createRoom(String roomId) {
        var room = new RaceRoom(roomId);
        rooms.put(roomId, room);
        return room;
    }

    public RaceRoom getRoom(String roomId) {
        return rooms.get(roomId);
    }

    public void joinRoom(long playerId, String roomId) {
        var room = rooms.computeIfAbsent(roomId, RaceRoom::new);
        room.addPlayer(playerId);
        playerRoomMap.put(playerId, roomId);
    }

    public void leaveRoom(long playerId) {
        String roomId = playerRoomMap.remove(playerId);
        if (roomId != null) {
            var room = rooms.get(roomId);
            if (room != null) room.removePlayer(playerId);
        }
    }

    public void tickAllRooms(long tick) {
        for (var room : rooms.values()) {
            room.tick(tick);
        }
    }

    public void broadcastFrame(String roomId, byte[] frameData) {
        var room = rooms.get(roomId);
        if (room != null) room.broadcast(frameData);
    }

    /** 清理空房间 */
    public void cleanupEmptyRooms() {
        rooms.entrySet().removeIf(e -> e.getValue().getPlayerCount() == 0);
    }
}
