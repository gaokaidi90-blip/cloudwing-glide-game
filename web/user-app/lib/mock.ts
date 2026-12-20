// ============================================================
// Mock 数据：字段名与 P2 契约（docs/p2/openapi.yaml）完全一致
// 接口联调时只需把 mockFetch 换成真实 fetch，页面零改动
// ============================================================

export interface LevelProgress {
  levelId: string;
  name: string;
  stars: 0 | 1 | 2 | 3;
  bestScore: number | null;
  bestDurationMs: number | null;
  unlocked: boolean;
  unlockCondition?: string;
  ghostReplayAvailable: boolean;
  sceneImage: string; // generated-images 素材映射
}

export const LEVELS: LevelProgress[] = [
  {
    levelId: 'level_01',
    name: '教学云谷',
    stars: 3,
    bestScore: 9820,
    bestDurationMs: 108000,
    unlocked: true,
    ghostReplayAvailable: true,
    sceneImage: 'A_3D_game_scene_morning_cloud_2026-12-16_10-38-54.png',
  },
  {
    levelId: 'level_02',
    name: '晨风草原',
    stars: 2,
    bestScore: 8640,
    bestDurationMs: 132000,
    unlocked: true,
    ghostReplayAvailable: false,
    sceneImage: 'A_3D_game_scene_grassland_lev_2026-12-16_10-39-08.png',
  },
  {
    levelId: 'level_03',
    name: '风车峡谷',
    stars: 0,
    bestScore: null,
    bestDurationMs: null,
    unlocked: false,
    unlockCondition: '第 2 关（晨风草原）达到 1 星',
    ghostReplayAvailable: false,
    sceneImage: 'A_3D_game_scene_narrow_canyon_2026-12-16_10-39-39.png',
  },
  {
    levelId: 'level_04',
    name: '雪山云海',
    stars: 0,
    bestScore: null,
    bestDurationMs: null,
    unlocked: false,
    unlockCondition: '第 3 关（风车峡谷）达到 1 星',
    ghostReplayAvailable: false,
    sceneImage: 'A_3D_game_scene_snowy_mountai_2026-12-16_10-40-05.png',
  },
  {
    levelId: 'level_05',
    name: '雷暴边缘',
    stars: 0,
    bestScore: null,
    bestDurationMs: null,
    unlocked: false,
    unlockCondition: '第 4 关（雪山云海）达到 1 星',
    ghostReplayAvailable: false,
    sceneImage: 'A_3D_game_scene_thunderstorm_2026-12-16_10-40-30.png',
  },
  {
    levelId: 'level_06',
    name: '星空之巅',
    stars: 0,
    bestScore: null,
    bestDurationMs: null,
    unlocked: false,
    unlockCondition: '第 5 关（雷暴边缘）达到 1 星',
    ghostReplayAvailable: false,
    sceneImage: 'A_3D_game_scene_starry_sky_pe_2026-12-16_10-41-02.png',
  },
];

// 星级阈值（P2 /levels/{id}/thresholds）：基准时间 = 黄金路径 × 1.25
export const LEVEL_THRESHOLDS: Record<string, { goldenPathMs: number; baseTimeMs: number }> = {
  level_01: { goldenPathMs: 90000, baseTimeMs: 112500 },
  level_02: { goldenPathMs: 120000, baseTimeMs: 150000 },
  level_03: { goldenPathMs: 138000, baseTimeMs: 172500 },
  level_04: { goldenPathMs: 156000, baseTimeMs: 195000 },
  level_05: { goldenPathMs: 174000, baseTimeMs: 217500 },
  level_06: { goldenPathMs: 198000, baseTimeMs: 247500 },
};

export interface StatsData {
  summary: {
    totalRaces: number;
    winRate: number;
    bestTimes: Record<string, number>;
    ratingDistribution: { S: number; A: number; B: number; C: number };
  };
  tracks: {
    technique: number;
    route: number;
    speed: number;
    weights: { technique: number; route: number; speed: number };
    weightedTotal: number;
  };
  radar: { windReading: number; routePrecision: number; energyManagement: number; powerEfficiency: number };
  trend: { metric: string; points: { date: string; value: number }[] };
}

export const STATS_SINGLE: StatsData = {
  summary: {
    totalRaces: 42,
    winRate: 0.64,
    bestTimes: { level_01: 108000, level_02: 132000 },
    ratingDistribution: { S: 8, A: 15, B: 12, C: 7 },
  },
  tracks: {
    technique: 812,
    route: 745,
    speed: 690,
    weights: { technique: 0.5, route: 0.35, speed: 0.15 },
    weightedTotal: 770,
  },
  radar: { windReading: 82, routePrecision: 76, energyManagement: 88, powerEfficiency: 71 },
  trend: {
    metric: 'score',
    points: [
      { date: '2026-11-17', value: 7200 },
      { date: '2026-11-24', value: 7550 },
      { date: '2026-12-01', value: 7910 },
      { date: '2026-12-08', value: 8240 },
      { date: '2026-12-15', value: 8640 },
    ],
  },
};

export const STATS_RACE: StatsData = {
  ...STATS_SINGLE,
  tracks: {
    technique: 690,
    route: 760,
    speed: 815,
    weights: { technique: 0.2, route: 0.25, speed: 0.55 },
    weightedTotal: 762,
  },
};

export interface LeaderboardItem {
  finishRank: number;
  playerId: number;
  nicknameMasked: string;
  levelId: string;
  durationMs: number;
  score: number;
  rating: 'S' | 'A' | 'B' | 'C' | null;
  flagged: boolean;
}

export const LEADERBOARD: LeaderboardItem[] = [
  { finishRank: 1, playerId: 10086, nicknameMasked: '追*者', levelId: 'level_02', durationMs: 125000, score: 9210, rating: 'S', flagged: false },
  { finishRank: 1, playerId: 10087, nicknameMasked: '云*手', levelId: 'level_02', durationMs: 125000, score: 9210, rating: 'S', flagged: false },
  { finishRank: 3, playerId: 10088, nicknameMasked: '风*客', levelId: 'level_02', durationMs: 127800, score: 9050, rating: 'A', flagged: false },
  { finishRank: 4, playerId: 10089, nicknameMasked: '晨*光', levelId: 'level_02', durationMs: 131200, score: 8830, rating: 'A', flagged: false },
  { finishRank: 5, playerId: 10090, nicknameMasked: '雪*线', levelId: 'level_02', durationMs: 134500, score: 8620, rating: 'B', flagged: false },
  { finishRank: 6, playerId: 10091, nicknameMasked: '谷*风', levelId: 'level_02', durationMs: 138900, score: 8410, rating: 'B', flagged: false },
  { finishRank: 7, playerId: 10092, nicknameMasked: '翼*影', levelId: 'level_02', durationMs: 142300, score: 8200, rating: 'B', flagged: false },
  { finishRank: 8, playerId: 10093, nicknameMasked: '星*尘', levelId: 'level_02', durationMs: 146700, score: 7990, rating: 'C', flagged: false },
  { finishRank: 9, playerId: 10094, nicknameMasked: '雾*峰', levelId: 'level_02', durationMs: 150100, score: 7780, rating: 'C', flagged: false },
  { finishRank: 10, playerId: 10095, nicknameMasked: '岚*歌', levelId: 'level_02', durationMs: 153200, score: 7600, rating: 'C', flagged: false },
];

export interface WalletData {
  windCoin: number;
  seasonScore: number;
  achievementPoint: number;
  todayDelta: { windCoin: number; seasonScore: number; achievementPoint: number };
  lastChangeReason: string;
}

export const WALLET: WalletData = {
  windCoin: 1280,
  seasonScore: 3420,
  achievementPoint: 560,
  todayDelta: { windCoin: 120, seasonScore: 80, achievementPoint: 0 },
  lastChangeReason: '每日任务：完成 3 场计时挑战',
};

export const SEASON_INFO = {
  type: 'season' as const,
  season: { code: 'S2026W02', name: '2026 冬季赛', remainingDays: 12, scoreClearAt: '2027-01-31T23:59:59+08:00' },
};

// 模拟网络延迟，便于演示四态
export function mockFetch<T>(data: T, delay = 600): Promise<T> {
  return new Promise((resolve) => setTimeout(() => resolve(data), delay));
}
