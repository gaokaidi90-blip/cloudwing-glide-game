using UnityEngine;

namespace CloudWing.Data
{
    /// <summary>配置加载器：从本地 JSON / 服务端热更（P13 配置中心）读取参数。
    /// 参数分组与 P13 固定字段名一致：flight / wind / score / comfort。</summary>
    public class ConfigLoader
    {
        [System.Serializable]
        public class FlightConfig
        {
            public float mass = 80f;
            public float wingArea = 1.6f;
            public float clMax = 1.4f;
            public float stallAngle = 18f;
            public float pitchRate = 60f;
            public float glideRatioTarget = 12f;
        }

        [System.Serializable]
        public class WindConfig
        {
            public float thermalRadius = 12f;
            public float thermalLift = 3f;
            public float thermalCap = 1000f;
            public float tailwindBoost = 6f;
            public float gustAmplitude = 0.4f;
        }

        [System.Serializable]
        public class ScoreConfig
        {
            public float orbValue = 100f;
            public float ringValue = 500f;
            public float centerBonus = 200f;
            public float riskRate = 1.5f;
            public float riskCap = 800f;
            public float comboWindow = 2.5f;
        }

        [System.Serializable]
        public class ComfortConfig
        {
            public float camRollMax = 15f;      // 镜头侧倾上限（度）
            public float camRollDamp = 0.3f;   // 镜头平滑系数
            public float fovBase = 60f;        // 基础 FOV
            public float fovDelta = 8f;        // 动态 FOV 幅度
            public float shakeAmp = 0.2f;      // 屏幕抖动幅度上限
            public float vignetteSpeed = 0.5f; // 暗角速度
        }

        [System.Serializable]
        public class RootConfig
        {
            public FlightConfig flight = new();
            public WindConfig wind = new();
            public ScoreConfig score = new();
            public ComfortConfig comfort = new();
        }

        private static RootConfig _cache;

        public static RootConfig Load()
        {
            if (_cache != null) return _cache;
            var text = Resources.Load<TextAsset>("config").text;
            _cache = JsonUtility.FromJson<RootConfig>(text);
            return _cache;
        }

        public static void Reload() => _cache = null;
    }
}
