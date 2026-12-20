using UnityEngine;
using UnityEngine.UI;
using CloudWing.Common;
using CloudWing.Score;
using CloudWing.Data;

namespace CloudWing.UI
{
    /// <summary>结算界面：评级 S/A/B/C、星级、三轨分、四维雷达、时长、迫降标记。
    /// 订阅 RaceFinishedEvent，由 UIManager 激活。</summary>
    public class SettlementUI : MonoBehaviour
    {
        [Header("Bindings")]
        [SerializeField] private GameObject panel;
        [SerializeField] private Text ratingText;
        [SerializeField] private Text starsText;
        [SerializeField] private Text durationText;
        [SerializeField] private Text scoreText;
        [SerializeField] private Text techniqueText;
        [SerializeField] private Text routeText;
        [SerializeField] private Text speedText;
        [SerializeField] private Text forcedLandingText;
        [SerializeField] private Button retryButton;
        [SerializeField] private Button nextLevelButton;

        private void OnEnable()
        {
            EventBus.Subscribe<RaceFinishedEvent>(OnRaceFinished);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<RaceFinishedEvent>(OnRaceFinished);
        }

        private void OnRaceFinished(RaceFinishedEvent evt)
        {
            panel.SetActive(true);

            ratingText.text = evt.Rating;
            ratingText.color = evt.Rating switch
            {
                "S" => new Color(1f, 0.84f, 0f),
                "A" => new Color(0.24f, 0.42f, 0.62f),
                "B" => new Color(0.36f, 0.45f, 0.57f),
                _ => new Color(0.75f, 0.31f, 0.30f),
            };

            starsText.text = new string('★', evt.Stars) + new string('☆', 3 - evt.Stars);
            durationText.text = $"{(evt.DurationMs / 1000f):F2} 秒";
            scoreText.text = $"{evt.Score:F0}";

            techniqueText.text = $"T: {evt.Score * 0.5f:F0}";
            routeText.text = $"R: {evt.Score * 0.35f:F0}";
            speedText.text = $"C: {evt.Score * 0.15f:F0}";

            forcedLandingText.gameObject.SetActive(evt.ForcedLanding);
            if (evt.ForcedLanding) forcedLandingText.text = "迫降";

            // 保存进度
            SaveRepository.UpdateLevelProgress(
                evt.LevelId, evt.Stars, evt.Score, evt.DurationMs);

            // 解锁检查
            var stars = SaveRepository.GetStars(evt.LevelId);
            nextLevelButton.interactable = stars >= 1 && evt.LevelId < 5;
        }

        public void Hide() => panel.SetActive(false);

        public void OnRetry() { Hide(); }
        public void OnNextLevel() { Hide(); }
    }
}
