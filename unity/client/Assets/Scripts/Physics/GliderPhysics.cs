using UnityEngine;

namespace CloudWing.Physics
{
    /// <summary>滑翔物理：倾侧转向、俯仰俯冲/爬升、翼力条与借力冷却。
    /// 参数名与 P13 配置中心 flight 组一致：mass / wingArea / clMax / stallAngle / pitchRate / glideRatioTarget。</summary>
    public class GliderPhysics
    {
        // —— flight 参数（来自配置中心，ConfigLoader 注入）——
        public float Mass = 80f;              // kg
        public float WingArea = 1.6f;        // m²
        public float ClMax = 1.4f;           // 最大升力系数
        public float StallAngle = 18f;       // 失速迎角（度）
        public float PitchRate = 60f;        // 俯仰角速度（度/秒）
        public float GlideRatioTarget = 12f; // 目标滑翔比

        // —— 运行时状态 ——
        public Vector3 Velocity;      // m/s
        public float Altitude = 500f; // 高度 m
        public float WingForce = 100f;// 翼力 0—100
        public float FlapCooldown;    // 借力冷却剩余秒

        private const float FlapCooldownSec = 2f;
        private const float FlapLift = 15f;      // 单次借力的短时升力
        private const float SafeAltitude = 60f;  // 安全高度线
        public float SafeAltitudeLine => SafeAltitude;

        public void Tick(float dt, IGliderControls ctl)
        {
            // 1) 借力：消耗翼力，冷却 2 秒，不可连续爬升
            if (ctl.FlapRequested && FlapCooldown <= 0f && WingForce >= 20f)
            {
                Altitude += FlapLift;
                WingForce -= 20f;
                FlapCooldown = FlapCooldownSec;
            }
            FlapCooldown = Mathf.Max(0f, FlapCooldown - dt);

            // 2) 翼力自然损耗与恢复（云层穿越可在 WindField 里快速回满）
            WingForce = Mathf.Clamp(WingForce - dt * 0.8f, 0f, 100f);

            // 3) 俯仰：前倾俯冲加速降高度，后仰爬升减速
            var pitch = ctl.Pitch; // -1～1，前倾为负
            var dive = Mathf.Max(0f, -pitch);
            var climb = Mathf.Max(0f, pitch);
            Velocity += Vector3.down * (dive * 9.8f * dt) + Vector3.up * (climb * 4f * dt);

            // 4) 失速：迎角超过失速角且速度不足 → 掉高度
            var aoaDeg = Mathf.Abs(pitch) * StallAngle * 2f;
            if (aoaDeg > StallAngle && Velocity.magnitude < 12f && WingForce < 10f)
                Altitude -= dt * 6f;

            // 5) 重力滑翔：按滑翔比换算水平速度
            var forward = Velocity.normalized == Vector3.zero ? Vector3.forward : Velocity.normalized;
            var levelSpeed = GlideRatioTarget * Mathf.Max(0f, Altitude / 100f) * 2f;
            Velocity = Vector3.Lerp(Velocity, forward * levelSpeed, dt * 0.5f);

            // 6) 高度演化
            Altitude = Mathf.Max(0f, Altitude - dt * (dive * 6f - climb * 3f + (WingForce < 5f ? 2f : 0f)));
        }

        /// <summary>低于安全线持续 3 秒判定迫降；紧急借力可触发一次容错。</summary>
        public bool IsForcedLanding(float timeBelowLine, bool emergencyFlapUsed)
            => timeBelowLine >= 3f && !emergencyFlapUsed;
    }

    /// <summary>物理层只依赖这个窄接口，不直接引用输入层实现（分层约束）。</summary>
    public interface IGliderControls
    {
        float Pitch { get; }
        float Tilt { get; }
        bool FlapRequested { get; }
        bool EmergencyFlapRequested { get; }
    }
}
