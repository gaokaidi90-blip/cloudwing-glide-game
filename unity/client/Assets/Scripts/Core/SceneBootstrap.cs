using UnityEngine;
using CloudWing.Core;
using CloudWing.Level;
using CloudWing.World;
using CloudWing.Input;
using CloudWing.Data;

namespace CloudWing.Core
{
    /// <summary>场景启动器：加载关卡脚本 → 填充风场 → 生成航点环与光点 → 启动比赛。
    /// 挂载到场景级 Bootstrap GameObject 上。</summary>
    public class SceneBootstrap : MonoBehaviour
    {
        [Header("Level")]
        [SerializeField] private int startLevelId = 0;

        [Header("Prefabs")]
        [SerializeField] private GameObject ringPrefab;
        [SerializeField] private GameObject orbPrefab;
        [SerializeField] private Transform contentRoot;

        [Header("Systems")]
        [SerializeField] private GliderController gliderController;
        [SerializeField] private WindFieldVisualizer visualizer;

        private LevelScript _script;
        private float _raceStartTime;

        private void Start()
        {
            LoadLevel(startLevelId);
        }

        public void LoadLevel(int levelId)
        {
            _script = LevelScripts.Load(levelId);

            // 1) 填充风场
            gliderController.Physics.WingForce = 100f;
            gliderController.Physics.Altitude = 500f;

            // 2) 生成航点环
            if (ringPrefab != null)
                foreach (var ring in _script.Rings)
                {
                    var go = Instantiate(ringPrefab, ring.Position, Quaternion.identity, contentRoot);
                    go.name = $"Ring_{levelId}_{_script.Rings.IndexOf(ring)}";
                    var trigger = go.GetComponent<RingTrigger>();
                    if (trigger == null) trigger = go.AddComponent<RingTrigger>();
                    trigger.Init(ring.Radius, gliderController);
                }

            // 3) 生成光点
            if (orbPrefab != null)
                foreach (var orb in _script.Orbs)
                {
                    var go = Instantiate(orbPrefab, orb, Quaternion.identity, contentRoot);
                    go.name = $"Orb_{levelId}_{_script.Orbs.IndexOf(orb)}";
                    var trigger = go.GetComponent<OrbTrigger>();
                    if (trigger == null) trigger = go.AddComponent<OrbTrigger>();
                    trigger.Init(gliderController);
                }

            // 4) 风场可视化
            if (visualizer != null)
                foreach (var wind in _script.WindLayout)
                {
                    var center = wind.Zone.center;
                    switch (wind.Kind)
                    {
                        case WindElementKind.ThermalColumn:
                            visualizer.SpawnThermal(center, wind.ThermalRadius, 999f);
                            break;
                        case WindElementKind.TailwindBand:
                            visualizer.SpawnTailwind(center, 30f, 999f);
                            break;
                        case WindElementKind.TurbulenceCloud:
                            visualizer.SpawnTurbulence(center, wind.Zone.extents.x, 999f);
                            break;
                        case WindElementKind.DownZone:
                            visualizer.SpawnDownZone(center, wind.Zone.extents.x, 999f);
                            break;
                    }
                }

            // 5) 启动比赛
            _raceStartTime = Time.time;
        }

        public void RestartLevel() => LoadLevel(_script.LevelId);
        public void NextLevel() => LoadLevel(_script.LevelId + 1);
    }
}
