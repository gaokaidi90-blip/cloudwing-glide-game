using UnityEngine;
using CloudWing.Input;
using CloudWing.Physics;
using CloudWing.World;
using CloudWing.Score;
using CloudWing.Common;

namespace CloudWing.Core
{
    /// <summary>滑翔者控制器：把输入→物理→位移→得分串成一条线。
    /// 挂载到玩家 GameObject 上，负责每帧移动 transform。</summary>
    [RequireComponent(typeof(CharacterController))]
    public class GliderController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private InputController input;
        [SerializeField] private GliderPhysics physics;
        [SerializeField] private ScoreSystem score;
        [SerializeField] private WindField windField;
        [SerializeField] private ComfortSystem comfort;

        [Header("Movement")]
        [SerializeField] private float turnRate = 120f;   // 度/秒
        [SerializeField] private float moveSpeed = 18f;   // 基础前进速度 m/s
        [SerializeField] private float gravity = -9.8f;
        [SerializeField] private float liftMultiplier = 2.5f;

        private CharacterController _cc;
        private float _timeBelowSafe;
        private bool _emergencyUsed;

        public GliderPhysics Physics => physics;
        public ScoreSystem Score => score;
        public float Altitude => physics.Altitude;
        public float WingForce => physics.WingForce;
        public float Speed => moveSpeed;
        public bool IsForcedLanding => physics.IsForcedLanding(_timeBelowSafe, _emergencyUsed);

        private void Awake()
        {
            _cc = GetComponent<CharacterController>();
            physics = new GliderPhysics();
            score = new ScoreSystem();
            windField = new WindField();
        }

        private void Update()
        {
            var dt = Time.deltaTime;

            // 1) 输入 → 物理
            var ctl = new PhysicsGliderControls(input);
            physics.Tick(dt, ctl);

            // 2) 转向：左右倾斜 → 绕 Y 轴旋转
            var turnDeg = input.Tilt * turnRate * dt;
            transform.Rotate(0f, turnDeg, 0f);

            // 3) 俯仰：前后倾斜 → 上下移动 + 前倾加速
            var pitch = input.Pitch; // -1 前倾俯冲, +1 后仰爬升
            var verticalSpeed = pitch * liftMultiplier + gravity * (1f + Mathf.Max(0f, -pitch) * 0.5f);
            physics.Altitude = Mathf.Max(0f, physics.Altitude + verticalSpeed * dt);

            // 4) 位移：前进 + 高度变化
            var forward = transform.forward * moveSpeed * dt;
            var up = Vector3.up * verticalSpeed * dt;
            _cc.Move(forward + up);

            // 5) 风场
            var state = new GlideState
            {
                Position = transform.position,
                Altitude = physics.Altitude,
                Speed = moveSpeed,
                WingForce = physics.WingForce,
            };
            windField.Tick(state, dt, out var hit);

            // 6) 安全线
            if (physics.Altitude < physics.SafeAltitudeLine)
            {
                _timeBelowSafe += dt;
                if (input.EmergencyFlap && !_emergencyUsed)
                {
                    _emergencyUsed = true;
                    physics.Altitude += 15f;
                }
            }
            else _timeBelowSafe = 0f;

            // 7) 得分采集（由 RingTrigger / OrbTrigger 调用，这里只做计时）
            score.Tick(dt);
        }

        public void CollectOrb() => score.CollectOrb();
        public void PassRing(bool precise) => score.PassRing(precise);

        /// <summary>适配器：InputController → IGliderControls</summary>
        private class PhysicsGliderControls : IGliderControls
        {
            private readonly InputController _input;
            public PhysicsGliderControls(InputController i) => _input = i;
            public float Pitch => _input.Pitch;
            public float Tilt => _input.Tilt;
            public bool FlapRequested => _input.Flap;
            public bool EmergencyFlapRequested => _input.EmergencyFlap;
        }
    }
}
