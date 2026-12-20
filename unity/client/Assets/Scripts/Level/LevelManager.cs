using UnityEngine;

namespace CloudWing.Level
{
    /// <summary>6 关定义：教学云谷 → 晨风草原 → 风车峡谷 → 雪山云海 → 雷暴边缘 → 星空之巅。
    /// 解锁规则：第 N 关需第 N-1 关 ≥1 星。星级阈值来自「基准时间 = 黄金路径 × 1.25」。</summary>
    public enum LevelId
    {
        TutorialValley = 0,   // 教学云谷
        Grassland = 1,        // 晨风草原
        WindmillCanyon = 2,   // 风车峡谷
        SnowSea = 3,          // 雪山云海
        ThunderEdge = 4,     // 雷暴边缘
        StarPeak = 5,         // 星空之巅
    }

    public static class LevelIds
    {
        public static readonly string[] Names =
        {
            "教学云谷", "晨风草原", "风车峡谷", "雪山云海", "雷暴边缘", "星空之巅",
        };

        public static readonly float[] GoldenPathMs =
        {
            90000f, 120000f, 138000f, 156000f, 174000f, 198000f, // 黄金路径时间（毫秒）
        };

        public static float BaseTimeMs(int levelId) => GoldenPathMs[levelId] * Score.RatingCalculator.BaseTimeFactor;

        public static bool IsUnlocked(int levelId, int[] stars)
        {
            if (levelId == 0) return true;
            return stars[levelId - 1] >= 1;
        }
    }

    /// <summary>关卡管理器：单局流程编排（开始 → 飞行 → 结算），串联物理/风场/得分/UI。</summary>
    public class LevelManager
    {
        public int CurrentLevel { get; private set; }
        public float LevelStartTime { get; private set; }

        public void StartLevel(int levelId)
        {
            CurrentLevel = levelId;
            LevelStartTime = Time.time;
        }

        public float ElapsedMs => (Time.time - LevelStartTime) * 1000f;

        public bool IsTimedOut(float maxDurationMs) => ElapsedMs > maxDurationMs;
    }
}
