using UnityEngine;
using CloudWing.Core;

namespace CloudWing.Core
{
    /// <summary>航点环触发器：穿过环 → 得分 + 精准判定。</summary>
    public class RingTrigger : MonoBehaviour
    {
        private float _radius;
        private GliderController _glider;
        private bool _passed;

        public void Init(float radius, GliderController glider)
        {
            _radius = radius;
            _glider = glider;
            // 球体碰撞器
            var col = GetComponent<SphereCollider>();
            if (col == null) col = gameObject.AddComponent<SphereCollider>();
            col.radius = radius;
            col.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_passed || other.GetComponent<GliderController>() == null) return;
            _passed = true;

            // 精准判定：距离环中心 < 半径 30%
            var precise = Vector3.Distance(transform.position, other.transform.position) < _radius * 0.3f;
            _glider.PassRing(precise);

            // 视觉反馈：中心闪光
            GetComponent<Renderer>()?.material?.SetColor("_EmissionColor",
                precise ? new Color(1f, 0.84f, 0f) : new Color(0.5f, 0.8f, 1f));
        }
    }
}
