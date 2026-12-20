using System.Collections.Generic;
using UnityEngine;
using CloudWing.World;

namespace CloudWing.World
{
    /// <summary>风场可视化：上升气流=金色粒子柱，顺风带=流线，乱流=暗色涡流。
    /// 挂载到场景级 GameObject 上，每帧更新粒子系统参数。</summary>
    public class WindFieldVisualizer : MonoBehaviour
    {
        [System.Serializable]
        public class VisualConfig
        {
            public ParticleSystem thermalPrefab;     // 金色粒子柱
            public ParticleSystem tailwindPrefab;    // 流线
            public ParticleSystem turbulencePrefab;  // 暗色涡流
            public ParticleSystem downzonePrefab;    // 下降区
            public Color thermalColor = new Color(1f, 0.84f, 0f, 0.3f);
            public Color tailwindColor = new Color(0.5f, 0.8f, 1f, 0.2f);
            public Color turbulenceColor = new Color(0.15f, 0.1f, 0.2f, 0.5f);
        }

        [SerializeField] private VisualConfig config;
        private readonly List<ParticleSystem> _active = new();

        public void SpawnThermal(Vector3 position, float radius, float duration)
        {
            var ps = Instantiate(config.thermalPrefab, position, Quaternion.identity, transform);
            var main = ps.main;
            main.startColor = config.thermalColor;
            main.startLifetime = duration;
            var shape = ps.shape;
            shape.radius = radius;
            _active.Add(ps);
        }

        public void SpawnTailwind(Vector3 position, float length, float duration)
        {
            var ps = Instantiate(config.tailwindPrefab, position, Quaternion.identity, transform);
            var main = ps.main;
            main.startColor = config.tailwindColor;
            main.startLifetime = duration;
            _active.Add(ps);
        }

        public void SpawnTurbulence(Vector3 position, float radius, float duration)
        {
            var ps = Instantiate(config.turbulencePrefab, position, Quaternion.identity, transform);
            var main = ps.main;
            main.startColor = config.turbulenceColor;
            main.startLifetime = duration;
            var shape = ps.shape;
            shape.radius = radius;
            _active.Add(ps);
        }

        public void SpawnDownZone(Vector3 position, float radius, float duration)
        {
            var ps = Instantiate(config.downzonePrefab, position, Quaternion.identity, transform);
            var main = ps.main;
            main.startLifetime = duration;
            var shape = ps.shape;
            shape.radius = radius;
            _active.Add(ps);
        }

        private void Update()
        {
            // 清理过期粒子
            for (int i = _active.Count - 1; i >= 0; i--)
                if (!_active[i].isPlaying) { Destroy(_active[i].gameObject); _active.RemoveAt(i); }
        }

        public void ClearAll()
        {
            foreach (var ps in _active) Destroy(ps.gameObject);
            _active.Clear();
        }
    }
}
