using UnityEngine;
using CloudWing.Input;
using CloudWing.Physics;

namespace CloudWing.Input
{
    /// <summary>输入驱动器：每帧采集输入 → 喂给物理层。MonoBehaviour 桥接。</summary>
    public class InputController : MonoBehaviour
    {
        [SerializeField] private IInputProvider provider;
        [SerializeField] private GliderPhysics physics;

        private float _tilt, _pitch;
        private bool _flap, _emergencyFlap;

        private void Update()
        {
            if (provider is GamepadGyroInput gyro) gyro.Update();
            _tilt = provider.GetTilt();
            _pitch = provider.GetPitch();
            _flap = provider.GetFlapInput();
            _emergencyFlap = provider.GetEmergencyFlap();
        }

        public float Tilt => _tilt;
        public float Pitch => _pitch;
        public bool Flap => _flap;
        public bool EmergencyFlap => _emergencyFlap;
        public IInputProvider Provider => provider;
    }
}
