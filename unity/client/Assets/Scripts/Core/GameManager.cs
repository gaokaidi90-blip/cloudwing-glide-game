using UnityEngine;
using CloudWing.Input;
using CloudWing.Physics;
using CloudWing.World;
using CloudWing.Score;
using CloudWing.Level;
using CloudWing.Data;
using CloudWing.UI;

namespace CloudWing.Core
{
    /// <summary>核心游戏管理器：串联输入 → 物理 → 风场 → 得分 → HUD → 结算。
    /// 分层约束：业务层（本类）不直接引用网络层；网络层通过事件回调注入。</summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Systems")]
        [SerializeField] private IInputProvider inputProvider;
        [SerializeField] private GliderPhysics physics;
        [SerializeField] private WindField windField;
        [SerializeField] private ScoreSystem score;
        [SerializeField] private LevelManager levelManager;
        [SerializeField] private HUDController hud;
        [SerializeField] private ComfortSystem comfort;

        [Header("State")]
        [SerializeField] private bool isRacing;
        [SerializeField] private float raceStartTime;
        [SerializeField] private float timeBelowSafeLine;
        [SerializeField] private bool emergencyFlapUsed;

        public GliderPhysics Physics => physics;
        public ScoreSystem Score => score;
        public LevelManager Level => levelManager;

        private void Awake()
        {
            if (Instance != null) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            // 加载配置 → 注入物理参数
            var cfg = ConfigLoader.Load();
            physics = new GliderPhysics
            {
                Mass = cfg.flight.mass,
                WingArea = cfg.flight.wingArea,
                ClMax = cfg.flight.clMax,
                StallAngle = cfg.flight.stallAngle,
                PitchRate = cfg.flight.pitchRate,
                GlideRatioTarget = cfg.flight.glideRatioTarget,
            };
            comfort = new ComfortSystem(cfg.comfort);
            score = new ScoreSystem
            {
                OrbValue = cfg.score.orbValue,
                RingValue = cfg.score.ringValue,
                CenterBonus = cfg.score.centerBonus,
                RiskRate = cfg.score.riskRate,
                RiskCap = cfg.score.riskCap,
                ComboWindow = cfg.score.comboWindow,
            };

            // 校准输入（3 秒内完成中位姿态校准）
            inputProvider.Calibrate();
        }

        private void Update()
        {
            if (!isRacing) return;

            var dt = Time.deltaTime;

            // 1) 输入 → 物理
            var glideState = new GlideState
            {
                Position = physics.transform.position,
                Altitude = physics.Altitude,
                Speed = physics.Velocity.magnitude,
                WingForce = physics.WingForce,
            };
            physics.Tick(dt, new GliderControlsAdapter(inputProvider));

            // 2) 风场
            windField.Tick(glideState, dt, out _);

            // 3) 得分
            score.Tick(dt);

            // 4) 安全线检测
            if (physics.Altitude < physics.SafeAltitudeLine)
            {
                timeBelowSafeLine += dt;
                if (inputProvider.GetEmergencyFlap() && !emergencyFlapUsed)
                {
                    emergencyFlapUsed = true;
                    physics.Altitude += 15f; // 紧急借力一次
                }
            }
            else timeBelowSafeLine = 0f;

            // 5) 迫降判定
            if (physics.IsForcedLanding(timeBelowSafeLine, emergencyFlapUsed))
            {
                FinishRace(forcedLanding: true);
                return;
            }

            // 6) 超时判定
            if (levelManager.IsTimedOut(300000f)) // 5 分钟上限
            {
                FinishRace(forcedLanding: true);
                return;
            }

            // 7) HUD
            hud?.UpdateHud(physics, score);
        }

        public void StartRace(int levelId)
        {
            isRacing = true;
            emergencyFlapUsed = false;
            timeBelowSafeLine = 0f;
            levelManager.StartLevel(levelId);
            raceStartTime = Time.time;
        }

        private void FinishRace(bool forcedLanding)
        {
            isRacing = false;
            var durationMs = levelManager.ElapsedMs;
            var ringAccuracy = score.RingsPassed > 0
                ? (float)score.PreciseRings / score.RingsPassed : 0f;
            var rating = RatingCalculator.RatingFor(
                durationMs, LevelIds.GoldenPathMs[levelManager.CurrentLevel],
                forcedLanding, ringAccuracy);
            var stars = RatingCalculator.StarsFor(rating);

            // 保存进度
            SaveRepository.UpdateLevelProgress(
                levelManager.CurrentLevel, stars,
                score.OrbScore + score.RingScore + score.RiskScore, durationMs);

            // 结算 UI（由 UIManager 订阅事件展示）
            EventBus.Publish(new RaceFinishedEvent
            {
                LevelId = levelManager.CurrentLevel,
                DurationMs = durationMs,
                Score = score.OrbScore + score.RingScore + score.RiskScore,
                Rating = rating,
                Stars = stars,
                ForcedLanding = forcedLanding,
            });
        }

        /// <summary>适配器：输入层 → 物理层接口，分层解耦。</summary>
        private class GliderControlsAdapter : IGliderControls
        {
            private readonly IInputProvider _input;
            public GliderControlsAdapter(IInputProvider input) => _input = input;
            public float Pitch => _input.GetPitch();
            public float Tilt => _input.GetTilt();
            public bool FlapRequested => _input.GetFlapInput();
            public bool EmergencyFlapRequested => _input.GetEmergencyFlap();
        }
    }

    public struct RaceFinishedEvent
    {
        public int LevelId;
        public float DurationMs;
        public float Score;
        public string Rating;
        public int Stars;
        public bool ForcedLanding;
    }
}
