using UnityEngine;

namespace CloudWing.World
{
    /// <summary>防眩晕舒适系统：Windlands / Eagle Flight 都因晕动症受挫，这是底线。
    /// 默认第三人称追尾 + 分级 FOV + 舒适视角选项；乱流扰动限制幅度。</summary>
    public class ComfortSystem
    {
        private readonly ConfigLoader.ComfortConfig _cfg;

        public ComfortSystem(ConfigLoader.ComfortConfig cfg) => _cfg = cfg;

        /// <summary>镜头侧倾：限制最大值 + 平滑阻尼，避免快速翻滚。</summary>
        public float ClampCameraRoll(float rawRoll)
        {
            var clamped = Mathf.Clamp(rawRoll, -_cfg.camRollMax, _cfg.camRollMax);
            return Mathf.Lerp(0f, clamped, _cfg.camRollDamp);
        }

        /// <summary>动态 FOV：速度越快 FOV 越大，幅度受限。</summary>
        public float DynamicFov(float baseSpeed, float currentSpeed)
        {
            var ratio = Mathf.Clamp01(currentSpeed / Mathf.Max(1f, baseSpeed));
            return _cfg.fovBase + ratio * _cfg.fovDelta;
        }

        /// <summary>屏幕抖动：乱流时轻抖，幅度有上限，避免过度刺激。</summary>
        public float ClampShake(float rawAmp)
        {
            return Mathf.Min(rawAmp, _cfg.shakeAmp);
        }

        /// <summary>暗角速度：舒适模式下暗角渐变更慢。</summary>
        public float VignetteSpeed => _cfg.vignetteSpeed;

        // 舒适视角选项（由玩家设置，SaveRepository 持久化）
        public bool FirstPersonView;
        public bool SnapTurn;       // 分段转向
        public bool VirtualCage;    // 虚拟笼限制视野
    }
}
