using UnityEngine;

namespace CloudWing.Input
{
    public enum InputQuality { Good, Drifting, Lost }

    /// <summary>输入抽象层：倾斜量统一归一化到 -1～1。体感只控制姿态，不控制速度档位。</summary>
    public interface IInputProvider
    {
        float GetTilt();           // 左右倾斜 → 转向
        float GetPitch();          // 前后倾斜 → 俯仰
        bool GetFlapInput();       // 上挥/空格 → 振翼借力（冷却 2 秒）
        bool GetEmergencyFlap();  // 紧急借力（迫降前一次容错）
        void Calibrate();         // 校准中位姿态（开始前 3 秒）
        InputQuality GetQuality();
    }

    /// <summary>手柄陀螺仪实现（主输入）。每帧只采样一次，避免平滑状态反复推进。</summary>
    public class GamepadGyroInput : IInputProvider
    {
        private const float TiltDeadzone = 0.15f;
        private const float PitchDeadzone = 0.10f;
        private const float SmoothTime = 0.15f;
        private const float MaxTiltAngle = 30f; // 30° 视为满偏

        private float _rawTilt, _rawPitch;
        private float _tilt, _pitch, _tiltVel, _pitchVel;
        private Quaternion _origin = Quaternion.identity;

        public void Update()
        {
            var sensor = UnityEngine.InputSystem.Gyroscope.current;
            if (sensor == null) { _rawTilt = _rawPitch = 0f; return; }
            var delta = Quaternion.Inverse(_origin) * sensor.attitude.ReadValue();
            _rawTilt = Mathf.Clamp(Mathf.DeltaAngle(0f, delta.eulerAngles.z), -MaxTiltAngle, MaxTiltAngle) / MaxTiltAngle;
            _rawPitch = Mathf.Clamp(Mathf.DeltaAngle(0f, delta.eulerAngles.x), -MaxTiltAngle, MaxTiltAngle) / MaxTiltAngle;
        }

        public float GetTilt() => Deadzone(_tilt, TiltDeadzone);
        public float GetPitch() => Deadzone(_pitch, PitchDeadzone);
        public bool GetFlapInput() => UnityEngine.InputSystem.Gamepad.current?.buttonSouth.wasPressedThisFrame ?? false;
        public bool GetEmergencyFlap() => UnityEngine.InputSystem.Gamepad.current?.buttonNorth.wasPressedThisFrame ?? false;

        private static float Deadzone(float v, float dz) => Mathf.Abs(v) < dz ? 0f : v;

        public void Calibrate()
        {
            var sensor = UnityEngine.InputSystem.Gyroscope.current;
            if (sensor != null) _origin = sensor.attitude.ReadValue();
            _tilt = _pitch = 0f; _tiltVel = _pitchVel = 0f;
        }

        public InputQuality GetQuality() =>
            UnityEngine.InputSystem.Gyroscope.current == null ? InputQuality.Lost : InputQuality.Good;
    }

    /// <summary>键盘备选实现（键盘 W/S 俯仰、A/D 转向、空格振翼）。</summary>
    public class KeyboardInput : IInputProvider
    {
        public float GetTilt()
        {
            var l = UnityEngine.Input.GetKey(KeyCode.A) ? -1f : 0f;
            var r = UnityEngine.Input.GetKey(KeyCode.D) ? 1f : 0f;
            return Mathf.Clamp(l + r, -1, 1);
        }
        public float GetPitch()
        {
            var f = UnityEngine.Input.GetKey(KeyCode.S) ? -1f : 0f;
            var b = UnityEngine.Input.GetKey(KeyCode.W) ? 1f : 0f;
            return Mathf.Clamp(f + b, -1, 1);
        }
        public bool GetFlapInput() => UnityEngine.Input.GetKeyDown(KeyCode.Space);
        public bool GetEmergencyFlap() => UnityEngine.Input.GetKeyDown(KeyCode.E);
        public void Calibrate() { }
        public InputQuality GetQuality() => InputQuality.Good;
    }
}
