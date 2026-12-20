using UnityEngine;

namespace CloudWing.Score
{
    /// <summary>得分系统（三轨制：技巧 T / 路线 R / 竞速 C；归一化 0—1000 由服务端结算，客户端只采集原始量）。
    /// 参数名与 P13 配置中心 score 组一致：orbValue / ringValue / centerBonus / riskRate / riskCap / comboWindow。</summary>
    public class ScoreSystem
    {
        public float OrbValue = 100f;        // 每个光点基础分
        public float RingValue = 500f;       // 穿过航点环
        public float CenterBonus = 200f;     // 精准穿环（环中心区域）
        public float RiskRate = 1.5f;        // 风险路线倍率（低空穿越/贴云壁）
        public float RiskCap = 800f;         // 风险路线加分上限
        public float ComboWindow = 2.5f;     // 连击窗口（秒），连击倍率 ×1.2—×3

        private float _comboTimer;
        private int _comboCount;

        public void Tick(float dt) => _comboTimer = Mathf.Max(0f, _comboTimer - dt);

        public void CollectOrb() // 光点：连击倍率 ×1.2—×3
        {
            _comboTimer = ComboWindow;
            _comboCount++;
            var mult = Mathf.Lerp(1.2f, 3f, Mathf.Clamp01(_comboCount / 10f));
            OrbScore += OrbValue * mult;
        }

        public void PassRing(bool precise) // 航点打卡 + 精准加分
        {
            RingScore += RingValue + (precise ? CenterBonus : 0f);
            PreciseRings += precise ? 1 : 0;
            RingsPassed++;
        }

        public void RiskBonus(float riskLevel01) // 风险路线：+300～+800 按风险等级
            => RiskScore = Mathf.Min(RiskCap, RiskScore + 300f + riskLevel01 * 500f);

        public float OrbScore, RingScore, RiskScore, FlightScore;
        public int RingsPassed, PreciseRings;

        public float TechniquePart => OrbScore + RiskScore;                 // 技巧 T
        public float RoutePart => RingScore + PreciseRings * CenterBonus;   // 路线 R
        public float SpeedPart => FlightScore;                              // 竞速 C（时长奖励等由结算补）
    }

    /// <summary>评级：S/A/B/C。基准时间 = 开发组黄金路径时间 × 1.25。
    /// S：≤0.85 倍基准且无迫降、精准穿环率 ≥80%；A 70%—84%；B 55%—69%；C &lt;55%。</summary>
    public static class RatingCalculator
    {
        public const float BaseTimeFactor = 1.25f;
        public const float SMaxRatio = 0.85f;
        public const float MinRingAccuracyForS = 0.80f;

        public static string RatingFor(float durationMs, float goldenPathMs, bool forcedLanding, float ringAccuracy)
        {
            if (forcedLanding) return "C";
            var baseMs = goldenPathMs * BaseTimeFactor;
            var ratio = durationMs / baseMs;
            if (ratio <= SMaxRatio && ringAccuracy >= MinRingAccuracyForS) return "S";
            if (ratio <= 0.95f) return "A";
            if (ratio <= 1.05f) return "B";
            return "C";
        }

        /// <summary>星级：S=3 / A=2 / B=1 / C=0。</summary>
        public static int StarsFor(string rating) => rating switch
        {
            "S" => 3, "A" => 2, "B" => 1, _ => 0,
        };
    }
}
