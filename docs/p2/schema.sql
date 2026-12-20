-- ============================================================
-- 云翼滑翔：风之航迹 · Web 端数据模型（P2）
-- MySQL 8.0 / utf8mb4 / utf8mb4_0900_ai_ci
-- 已有 4 表不动：t_player / t_race_record / t_level_progress / t_item_inventory
-- 注意：rank 是 MySQL 8.0 保留字，所有列名一律 finish_rank
-- ============================================================

-- ------------------------------------------------------------
-- 1. t_wallet：三币余额（全部整数列，禁止浮点）
-- ------------------------------------------------------------
CREATE TABLE t_wallet (
  id                BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  player_id         BIGINT UNSIGNED NOT NULL COMMENT '关联 t_player.id',
  wind_coin         INT UNSIGNED     NOT NULL DEFAULT 0 COMMENT '风币（可消耗）',
  season_score      INT UNSIGNED     NOT NULL DEFAULT 0 COMMENT '赛季积分（赛季末清零）',
  achievement_point INT UNSIGNED     NOT NULL DEFAULT 0 COMMENT '成就点（永久）',
  version           INT UNSIGNED     NOT NULL DEFAULT 0 COMMENT '乐观锁版本号',
  created_at        DATETIME(3)      NOT NULL DEFAULT CURRENT_TIMESTAMP(3),
  updated_at        DATETIME(3)      NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3),
  PRIMARY KEY (id),
  UNIQUE KEY uk_wallet_player (player_id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci COMMENT='三币余额';

-- ------------------------------------------------------------
-- 2. t_wallet_ledger：流水（含幂等键与关联单号）
-- ------------------------------------------------------------
CREATE TABLE t_wallet_ledger (
  id              BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  player_id       BIGINT UNSIGNED NOT NULL,
  wallet_id       BIGINT UNSIGNED NOT NULL COMMENT '关联 t_wallet.id',
  currency_type   ENUM('wind_coin','season_score','achievement_point') NOT NULL,
  delta           INT NOT NULL COMMENT '变动量，正负带符号，整数',
  balance_after   INT UNSIGNED NOT NULL COMMENT '变动后余额，整数',
  source_type     ENUM('daily_task','first_clear','season_settle','admin_grant','exchange','adjust') NOT NULL,
  source_ref      VARCHAR(64) NULL COMMENT '关联单号：任务ID/兑换单号/工单号',
  idempotency_key CHAR(64) NOT NULL COMMENT '请求幂等键，同键只入账一次',
  remark          VARCHAR(255) NULL,
  created_at      DATETIME(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3),
  PRIMARY KEY (id),
  UNIQUE KEY uk_ledger_idem (idempotency_key),
  KEY idx_ledger_player_time (player_id, created_at),
  KEY idx_ledger_source (source_type, source_ref),
  CONSTRAINT fk_ledger_wallet FOREIGN KEY (wallet_id) REFERENCES t_wallet(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci COMMENT='钱包流水';

-- ------------------------------------------------------------
-- 3. t_season：赛季起止与清零策略
-- ------------------------------------------------------------
CREATE TABLE t_season (
  id                BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  season_code       VARCHAR(32) NOT NULL COMMENT '赛季代号，如 S2026W02',
  name              VARCHAR(64) NOT NULL,
  start_at          DATETIME(3) NOT NULL,
  end_at            DATETIME(3) NOT NULL,
  score_reset_policy ENUM('clear_at_settle','carry_over') NOT NULL DEFAULT 'clear_at_settle'
                    COMMENT '赛季积分清零策略：结算时清零 / 结转',
  settle_rule       JSON NULL COMMENT '结算规则：奖励档位与发放方式',
  status            ENUM('draft','active','settled','archived') NOT NULL DEFAULT 'draft',
  created_at        DATETIME(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3),
  updated_at        DATETIME(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3),
  PRIMARY KEY (id),
  UNIQUE KEY uk_season_code (season_code),
  KEY idx_season_time (start_at, end_at)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci COMMENT='赛季';

-- ------------------------------------------------------------
-- 4. t_realname：实名（只存哈希 + 掩码，禁止明文）
-- ------------------------------------------------------------
CREATE TABLE t_realname (
  id            BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  player_id     BIGINT UNSIGNED NOT NULL,
  real_name_hash CHAR(64) NOT NULL COMMENT 'SHA-256 哈希',
  id_card_hash  CHAR(64) NOT NULL COMMENT 'SHA-256 哈希',
  masked_name   VARCHAR(32) NOT NULL COMMENT '张*',
  masked_id_card VARCHAR(32) NOT NULL COMMENT '110***********1234',
  status        ENUM('unverified','pending','verified','minor') NOT NULL DEFAULT 'unverified',
  verified_at   DATETIME(3) NULL,
  created_at    DATETIME(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3),
  updated_at    DATETIME(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3),
  PRIMARY KEY (id),
  UNIQUE KEY uk_realname_player (player_id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci COMMENT='实名（哈希+掩码）';

-- ------------------------------------------------------------
-- 5. t_item_catalog：涂装与特效目录
-- ------------------------------------------------------------
CREATE TABLE t_item_catalog (
  id             BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  item_id        VARCHAR(32) NOT NULL COMMENT '商品ID，如 paint_morning',
  name           VARCHAR(64) NOT NULL,
  category       ENUM('paint','trail_effect') NOT NULL,
  rarity         ENUM('common','rare','epic','legendary') NOT NULL DEFAULT 'common',
  icon_url       VARCHAR(255) NULL,
  wind_coin_price INT UNSIGNED NOT NULL COMMENT '兑换所需风币，整数',
  is_limited     TINYINT(1) NOT NULL DEFAULT 0,
  sale_start_at  DATETIME(3) NULL,
  sale_end_at    DATETIME(3) NULL,
  status         ENUM('draft','on_shelf','off_shelf') NOT NULL DEFAULT 'draft',
  is_deleted     TINYINT(1) NOT NULL DEFAULT 0 COMMENT '软删除标记',
  created_at     DATETIME(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3),
  updated_at     DATETIME(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3),
  PRIMARY KEY (id),
  UNIQUE KEY uk_item_id (item_id),
  KEY idx_item_category_status (category, status),
  KEY idx_item_sale (sale_start_at, sale_end_at)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci COMMENT='道具目录';

-- ------------------------------------------------------------
-- 6. t_exchange_order：兑换单（幂等键唯一索引防重复扣币）
-- ------------------------------------------------------------
CREATE TABLE t_exchange_order (
  id              BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  order_no        CHAR(20) NOT NULL COMMENT '兑换单号 EXyyyymmddnnn',
  player_id       BIGINT UNSIGNED NOT NULL,
  item_id         VARCHAR(32) NOT NULL,
  quantity        INT UNSIGNED NOT NULL DEFAULT 1,
  wind_coin_cost  INT UNSIGNED NOT NULL COMMENT '扣除风币总量，整数',
  status          ENUM('pending','confirmed','fulfilled','failed','cancelled') NOT NULL DEFAULT 'pending',
  idempotency_key CHAR(64) NOT NULL COMMENT '客户端请求幂等键',
  ledger_id       BIGINT UNSIGNED NULL COMMENT '关联流水ID',
  fail_reason     VARCHAR(255) NULL,
  created_at      DATETIME(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3),
  updated_at      DATETIME(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3),
  fulfilled_at    DATETIME(3) NULL,
  PRIMARY KEY (id),
  UNIQUE KEY uk_order_no (order_no),
  UNIQUE KEY uk_order_idem (idempotency_key),
  KEY idx_order_player_time (player_id, created_at),
  KEY idx_order_item (item_id),
  CONSTRAINT fk_order_ledger FOREIGN KEY (ledger_id) REFERENCES t_wallet_ledger(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci COMMENT='兑换单';

-- ============================================================
-- 对账 SQL（P8 用）：找出「流水求和 ≠ 余额」的所有账号
-- ============================================================
-- SELECT w.player_id,
--        w.wind_coin AS wallet_balance,
--        COALESCE(SUM(CASE WHEN l.currency_type='wind_coin' THEN l.delta END),0) AS ledger_sum
-- FROM t_wallet w
-- LEFT JOIN t_wallet_ledger l ON l.wallet_id = w.id AND l.currency_type='wind_coin'
-- GROUP BY w.player_id, w.wind_coin
-- HAVING w.wind_coin <> COALESCE(SUM(CASE WHEN l.currency_type='wind_coin' THEN l.delta END),0);
--
-- 兑换事务边界（P8 并发说明）：
-- BEGIN;
--   SELECT id, wind_coin, version FROM t_wallet WHERE player_id=? FOR UPDATE;  -- 行锁
--   INSERT INTO t_exchange_order (...) VALUES (...);                          -- 幂等键唯一索引挡重复
--   UPDATE t_wallet SET wind_coin=wind_coin-?, version=version+1 WHERE id=?;  -- 条件扣减
--   INSERT INTO t_wallet_ledger (...) VALUES (...);                          -- 流水同事务
-- COMMIT;
-- 任一失败整体回滚；同 idempotency_key 并发只有一个事务能插入成功，其余收到
-- duplicate key 后读回首次结果（BIZ_3004），绝不重复扣币。
