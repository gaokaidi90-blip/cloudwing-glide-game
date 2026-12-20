using UnityEngine;
using CloudWing.Core;

namespace CloudWing.Core
{
    /// <summary>光点触发器：收集 → 得分 + 连击。</summary>
    public class OrbTrigger : MonoBehaviour
    {
        private GliderController _glider;
        private bool _collected;

        public void Init(GliderController glider)
        {
            _glider = glider;
            var col = GetComponent<SphereCollider>();
            if (col == null) col = gameObject.AddComponent<SphereCollider>();
            col.radius = 2f;
            col.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_collected || other.GetComponent<GliderController>() == null) return;
            _collected = true;
            _glider.CollectOrb();

            // 视觉反馈：缩小消失
            Destroy(gameObject, 0.3f);
        }
    }
}
