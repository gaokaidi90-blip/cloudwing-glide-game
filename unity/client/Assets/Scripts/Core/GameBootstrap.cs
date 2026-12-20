using UnityEngine;
using UnityEngine.UI;
using CloudWing.Core;
using CloudWing.World;
using CloudWing.Input;
using CloudWing.Level;
using CloudWing.UI;
using CloudWing.Data;
using CloudWing.Net;

namespace CloudWing.Core
{
    /// <summary>一键启动器：挂载到场景里唯一的空 GameObject 上，按 Play 即飞。
    /// 自动生成：滑翔者模型、地形、天空盒、风场粒子、航点环、光点、HUD、结算 UI。
    /// 联网模式：连接 Netty 服务端，服务端权威状态同步。</summary>
    public class GameBootstrap : MonoBehaviour
    {
        [Header("Level")]
        [SerializeField] private int startLevelId = 0;

        [Header("Network")]
        [SerializeField] private bool networkedMode = false;
        [SerializeField] private string serverHost = "127.0.0.1";
        [SerializeField] private int serverPort = 9090;
        [SerializeField] private ulong playerId = 10001;
        [SerializeField] private string roomId = "room_default";

        private GliderController _glider;
        private LevelScript _script;
        private HUDAutoBinder _hud;
        private float _raceStartTime;
        private bool _isRacing;

        private void Start()
        {
            // 1) 天空盒 + 地形 + 关卡装饰
            TerrainGenerator.SetSkybox(startLevelId);
            var terrain = TerrainGenerator.Generate(startLevelId);
            LevelDecorationGenerator.GenerateDecor(startLevelId, terrain.transform);

            // 2) 滑翔者模型（运行时生成剪影轮廓）
            _glider = GliderModelGenerator.Create(new Vector3(0, 100, 0)).GetComponent<GliderController>();
            _glider.Physics.Altitude = 500f;
            _glider.Physics.WingForce = 100f;

            // 2b) 联网模式：连接服务端
            NetClient _netClient = null;
            if (networkedMode)
            {
                var netGo = new GameObject("NetClient");
                _netClient = netGo.AddComponent<NetClient>();
                var fields = typeof(NetClient).GetFields();
                // 通过反射设置私有字段（简化：直接用公开属性）
                _netClient.Connect();
            }

            // 3) 关卡脚本 → 风场 + 航点环 + 光点
            _script = LevelScripts.Load(startLevelId);
            GenerateRings();
            GenerateOrbs();
            GenerateWindVisuals();

            // 4) HUD（运行时生成 UI 元素）
            var canvasGo = new GameObject("GameCanvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGo.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasGo.AddComponent<GraphicRaycaster>();
            _hud = canvasGo.AddComponent<HUDAutoBinder>();
            _hud.Generate(canvas);

            // 5) 结算 UI（运行时生成）
            var settlementGo = new GameObject("Settlement");
            settlementGo.transform.SetParent(canvasGo.transform, false);
            settlementGo.AddComponent<SettlementUIGenerator>();

            // 6) 启动比赛
            _raceStartTime = Time.time;
            _isRacing = true;

            // 摄像机跟随
            var camGo = new GameObject("MainCamera");
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.Skybox;
            cam.fieldOfView = 60f;
            camGo.AddComponent<AudioListener>();
            var follow = camGo.AddComponent<CameraFollow>();
            follow.target = _glider.transform;
        }

        private void GenerateRings()
        {
            foreach (var ring in _script.Rings)
            {
                var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                go.name = $"Ring_{ring.Position}";
                go.transform.position = ring.Position;
                go.transform.localScale = Vector3.one * ring.Radius * 2f;
                go.GetComponent<Renderer>().material.color = new Color(0.24f, 0.42f, 0.62f, 0.3f);
                var col = go.GetComponent<SphereCollider>();
                col.isTrigger = true;
                go.AddComponent<RingTrigger>().Init(ring.Radius, _glider);
            }
        }

        private void GenerateOrbs()
        {
            foreach (var orb in _script.Orbs)
            {
                var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                go.name = $"Orb_{orb}";
                go.transform.position = orb;
                go.transform.localScale = Vector3.one * 1.5f;
                go.GetComponent<Renderer>().material.color = new Color(1f, 0.84f, 0f, 0.8f);
                var col = go.GetComponent<SphereCollider>();
                col.isTrigger = true;
                go.AddComponent<OrbTrigger>().Init(_glider);
            }
        }

        private void GenerateWindVisuals()
        {
            foreach (var wind in _script.WindLayout)
            {
                var center = wind.Zone.center;
                switch (wind.Kind)
                {
                    case WindElementKind.ThermalColumn:
                        ParticlePrefabGenerator.CreateThermal(center, wind.ThermalRadius);
                        break;
                    case WindElementKind.TailwindBand:
                        ParticlePrefabGenerator.CreateTailwind(center, 30f);
                        break;
                    case WindElementKind.TurbulenceCloud:
                        ParticlePrefabGenerator.CreateTurbulence(center, wind.Zone.extents.x);
                        break;
                    case WindElementKind.DownZone:
                        ParticlePrefabGenerator.CreateDownZone(center, wind.Zone.extents.x);
                        break;
                }
            }
        }

        private void Update()
        {
            if (!_isRacing) return;

            // 联网模式：发送输入到服务端，不走本地物理
            if (_netClient != null && _netClient.IsConnected)
            {
                var input = _glider.GetComponent<InputController>();
                if (input != null)
                    _netClient.SetInput(input.Tilt, input.Pitch, input.Flap, input.EmergencyFlap);
                _netClient.InterpolateAll(Time.deltaTime);
                var self = _netClient.GetSelf();
                if (self != null)
                {
                    _glider.transform.position = self.CurrentPos;
                    _glider.transform.rotation = self.CurrentRot;
                }
            }

            // HUD 更新
            var state = new GlideState
            {
                Altitude = _glider.Physics.Altitude,
                Speed = _glider.Speed,
                WingForce = _glider.Physics.WingForce,
            };
            _hud.UpdateHud(state);

            // 结算判定
            if (_glider.IsForcedLanding || Time.time - _raceStartTime > _script.MaxDuration)
            {
                _isRacing = false;
                var durationMs = (Time.time - _raceStartTime) * 1000f;
                var rating = RatingCalculator.RatingFor(
                    durationMs, _script.GoldenPathMs,
                    _glider.IsForcedLanding, 0f);
                EventBus.Publish(new RaceFinishedEvent
                {
                    LevelId = _script.LevelId,
                    DurationMs = durationMs,
                    Score = _glider.Score.OrbScore + _glider.Score.RingScore + _glider.Score.RiskScore,
                    Rating = rating,
                    Stars = RatingCalculator.StarsFor(rating),
                    ForcedLanding = _glider.IsForcedLanding,
                });
            }
        }
    }

    /// <summary>摄像机跟随：第三人称追尾。</summary>
    public class CameraFollow : MonoBehaviour
    {
        public Transform target;
        public Vector3 offset = new Vector3(0, 3f, -8f);
        public float smooth = 5f;

        private void LateUpdate()
        {
            if (target == null) return;
            var desired = target.position + offset;
            transform.position = Vector3.Lerp(transform.position, desired, smooth * Time.deltaTime);
            transform.LookAt(target);
        }
    }
}
