package com.cloudwing.race.db;

import java.sql.*;
import java.util.concurrent.ConcurrentHashMap;

/**
 * 数据库访问层：MySQL 8.0 + HikariCP 连接池。
 * 结算后写入 t_race_record / t_level_progress / t_wallet / t_wallet_ledger。
 * 注意：rank 是 MySQL 8.0 保留字，列名必须写 finish_rank。
 */
public class DatabaseManager {

    private static final String URL = "jdbc:mysql://localhost:3306/cloudwing?useSSL=false&serverTimezone=Asia/Shanghai&characterEncoding=utf8mb4";
    private static final String USER = "root";
    private static final String PASS = "changeme";

    private static HikariDataSource dataSource;

    public static void init() {
        HikariConfig config = new HikariConfig();
        config.setJdbcUrl(URL);
        config.setUsername(USER);
        config.setPassword(PASS);
        config.setMaximumPoolSize(20);
        config.setMinimumIdle(5);
        dataSource = new HikariDataSource(config);
    }

    public static Connection getConnection() throws SQLException {
        return dataSource.getConnection();
    }

    /** 结算写入竞速记录 */
    public static void saveRaceRecord(long playerId, String roomId, int finishRank,
                                       int score, long durationMs, long seed) {
        String sql = "INSERT INTO t_race_record (player_id, room_id, finish_rank, score, duration_ms, seed, created_at) " +
                     "VALUES (?, ?, ?, ?, ?, ?, NOW())";
        try (Connection conn = getConnection(); PreparedStatement ps = conn.prepareStatement(sql)) {
            ps.setLong(1, playerId);
            ps.setString(2, roomId);
            ps.setInt(3, finishRank);
            ps.setInt(4, score);
            ps.setLong(5, durationMs);
            ps.setLong(6, seed);
            ps.executeUpdate();
        } catch (SQLException e) {
            e.printStackTrace();
        }
    }

    /** 更新关卡进度 */
    public static void updateLevelProgress(long playerId, int levelId, int stars,
                                            int bestScore, long bestDurationMs) {
        String sql = "INSERT INTO t_level_progress (player_id, level_id, stars, best_score, updated_at) " +
                     "VALUES (?, ?, ?, ?, NOW()) " +
                     "ON DUPLICATE KEY UPDATE stars=GREATEST(stars, VALUES(stars)), " +
                     "best_score=GREATEST(best_score, VALUES(best_score)), " +
                     "best_duration_ms=IF(VALUES(best_duration_ms) < IFNULL(best_duration_ms, 999999999), VALUES(best_duration_ms), best_duration_ms), " +
                     "updated_at=NOW()";
        try (Connection conn = getConnection(); PreparedStatement ps = conn.prepareStatement(sql)) {
            ps.setLong(1, playerId);
            ps.setInt(2, levelId);
            ps.setInt(3, stars);
            ps.setInt(4, bestScore);
            ps.setLong(5, bestDurationMs);
            ps.executeUpdate();
        } catch (SQLException e) {
            e.printStackTrace();
        }
    }

    /** 兑换扣币（事务 + 行锁） */
    public static boolean exchangeItem(long playerId, String itemId, int quantity, String idempotencyKey) {
        String sql = "INSERT INTO t_exchange_order (order_no, player_id, item_id, quantity, wind_coin_cost, status, idempotency_key) " +
                     "VALUES (CONCAT('EX', DATE_FORMAT(NOW(), '%Y%m%d%H%i%s'), LPAD(?, 6, '0')), ?, ?, ?, " +
                     "(SELECT wind_coin_price FROM t_item_catalog WHERE item_id=?), 'pending', ?)";
        try (Connection conn = getConnection()) {
            conn.setAutoCommit(false);
            // 行锁扣减
            var lockSql = "SELECT id, wind_coin FROM t_wallet WHERE player_id=? FOR UPDATE";
            try (PreparedStatement lock = conn.prepareStatement(lockSql)) {
                lock.setLong(1, playerId);
                var rs = lock.executeQuery();
                if (!rs.next() || rs.getInt("wind_coin") < getItemPrice(itemId) * quantity) {
                    conn.rollback();
                    return false; // 余额不足
                }
                int walletId = rs.getInt("id");
                // 扣减
                var deduct = conn.prepareStatement("UPDATE t_wallet SET wind_coin=wind_coin-? WHERE id=?");
                deduct.setInt(1, getItemPrice(itemId) * quantity);
                deduct.setInt(2, walletId);
                deduct.executeUpdate();
                // 写流水
                var ledger = conn.prepareStatement("INSERT INTO t_wallet_ledger (player_id, wallet_id, currency_type, delta, balance_after, source_type, source_ref, idempotency_key) " +
                    "VALUES (?, ?, 'wind_coin', ?, ?, 'exchange', ?, ?)");
                ledger.setLong(1, playerId);
                ledger.setInt(2, walletId);
                ledger.setInt(3, -getItemPrice(itemId) * quantity);
                ledger.setInt(4, rs.getInt("wind_coin") - getItemPrice(itemId) * quantity);
                ledger.setString(5, itemId);
                ledger.setString(6, idempotencyKey);
                ledger.executeUpdate();
                // 写兑换单
                try (var order = conn.prepareStatement(sql)) {
                    order.setInt(1, 1); // 序号占位
                    order.setLong(2, playerId);
                    order.setString(3, itemId);
                    order.setInt(4, quantity);
                    order.setString(5, itemId);
                    order.setString(6, idempotencyKey);
                    order.executeUpdate();
                }
                conn.commit();
                return true;
            }
        } catch (SQLException e) {
            e.printStackTrace();
            return false;
        }
    }

    private static int getItemPrice(String itemId) {
        // 骨架：从 t_item_catalog 查询，实际应缓存
        return 300; // 默认值
    }
}
