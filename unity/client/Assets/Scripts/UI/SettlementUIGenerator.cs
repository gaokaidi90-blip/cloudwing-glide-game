using UnityEngine;
using UnityEngine.UI;
using CloudWing.Common;
using CloudWing.Score;
using CloudWing.Data;

namespace CloudWing.UI
{
    /// <summary>结算 UI 自动生成器：运行时用代码生成 Canvas 结算面板，替代手动搭建。
    /// 订阅 RaceFinishedEvent 自动弹出。</summary>
    public class SettlementUIGenerator : MonoBehaviour
    {
        private GameObject _panel;
        private Text _ratingText, _starsText, _durationText, _scoreText;
        private Text _techniqueText, _routeText, _speedText, _forcedLandingText;
        private Button _retryButton, _nextButton;

        private void OnEnable() => EventBus.Subscribe<RaceFinishedEvent>(OnRaceFinished);
        private void OnDisable() => EventBus.Unsubscribe<RaceFinishedEvent>(OnRaceFinished);

        public void Generate()
        {
            // Canvas
            var canvasGo = new GameObject("SettlementCanvas");
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGo.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasGo.AddComponent<GraphicRaycaster>();

            // 暗色遮罩
            var mask = new GameObject("Mask");
            mask.transform.SetParent(canvasGo.transform, false);
            var maskRt = mask.AddComponent<RectTransform>();
            maskRt.anchorMin = Vector2.zero; maskRt.anchorMax = Vector2.one;
            maskRt.offsetMin = Vector2.zero; maskRt.offsetMax = Vector2.zero;
            var maskImg = mask.AddComponent<Image>();
            maskImg.color = new Color(0, 0, 0, 0.6f);

            // 面板
            _panel = new GameObject("SettlementPanel");
            _panel.transform.SetParent(canvasGo.transform, false);
            var panelRt = _panel.AddComponent<RectTransform>();
            panelRt.anchorMin = new Vector2(0.15f, 0.15f);
            panelRt.anchorMax = new Vector2(0.85f, 0.85f);
            panelRt.offsetMin = Vector2.zero; panelRt.offsetMax = Vector2.zero;
            var panelImg = _panel.AddComponent<Image>();
            panelImg.color = new Color(0.12f, 0.22f, 0.37f, 0.95f); // 主色深底

            _panel.SetActive(false);

            // 评级大字
            _ratingText = MakeText(_panel, "Rating", new Vector2(0.35f, 0.75f), new Vector2(0.65f, 0.9f), 72, TextAnchor.MiddleCenter);
            // 星级
            _starsText = MakeText(_panel, "Stars", new Vector2(0.3f, 0.62f), new Vector2(0.7f, 0.72f), 36, TextAnchor.MiddleCenter);
            // 时长
            _durationText = MakeText(_panel, "Duration", new Vector2(0.1f, 0.5f), new Vector2(0.9f, 0.58f), 22, TextAnchor.MiddleCenter);
            // 总分
            _scoreText = MakeText(_panel, "Score", new Vector2(0.1f, 0.38f), new Vector2(0.9f, 0.46f), 28, TextAnchor.MiddleCenter);
            // 三轨分
            _techniqueText = MakeText(_panel, "T", new Vector2(0.1f, 0.28f), new Vector2(0.9f, 0.34f), 16, TextAnchor.MiddleCenter);
            _routeText = MakeText(_panel, "R", new Vector2(0.1f, 0.22f), new Vector2(0.9f, 0.28f), 16, TextAnchor.MiddleCenter);
            _speedText = MakeText(_panel, "C", new Vector2(0.1f, 0.16f), new Vector2(0.9f, 0.22f), 16, TextAnchor.MiddleCenter);
            // 迫降标记
            _forcedLandingText = MakeText(_panel, "ForcedLanding", new Vector2(0.1f, 0.08f), new Vector2(0.9f, 0.14f), 18, TextAnchor.MiddleCenter);
            _forcedLandingText.color = new Color(0.75f, 0.31f, 0.30f);

            // 按钮
            _retryButton = MakeButton(_panel, "Retry", new Vector2(0.2f, 0.02f), new Vector2(0.45f, 0.08f));
            _nextButton = MakeButton(_panel, "NextLevel", new Vector2(0.55f, 0.02f), new Vector2(0.8f, 0.08f));
        }

        private static Text MakeText(GameObject parent, string name, Vector2 anchorMin, Vector2 anchorMax, int fontSize, TextAnchor anchor)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin; rt.anchorMax = anchorMax;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            var text = go.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = fontSize;
            text.alignment = anchor;
            text.color = Color.white;
            text.raycastTarget = false;
            return text;
        }

        private static Button MakeButton(GameObject parent, string name, Vector2 anchorMin, Vector2 anchorMax)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin; rt.anchorMax = anchorMax;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            var img = go.AddComponent<Image>();
            img.color = new Color(0.24f, 0.42f, 0.62f);
            var btn = go.AddComponent<Button>();
            var colors = btn.colors;
            colors.highlightedColor = new Color(0.35f, 0.55f, 0.75f);
            colors.pressedColor = new Color(0.15f, 0.30f, 0.50f);
            btn.colors = colors;
            var label = MakeText(go, "Label", Vector2.zero, Vector2.one, 18, TextAnchor.MiddleCenter);
            label.text = name == "Retry" ? "重试" : "下一关";
            return btn;
        }

        private void OnRaceFinished(RaceFinishedEvent evt)
        {
            if (_panel == null) Generate();
            _panel.SetActive(true);

            _ratingText.text = evt.Rating;
            _ratingText.color = evt.Rating switch
            {
                "S" => new Color(1f, 0.84f, 0f),
                "A" => new Color(0.5f, 0.8f, 1f),
                "B" => new Color(0.6f, 0.7f, 0.8f),
                _ => new Color(0.75f, 0.31f, 0.30f),
            };

            _starsText.text = new string('★', evt.Stars) + new string('☆', 3 - evt.Stars);
            _durationText.text = $"时长 {evt.DurationMs / 1000f:F2} 秒";
            _scoreText.text = $"总分 {evt.Score:F0}";
            _techniqueText.text = $"技巧 T: {evt.Score * 0.5f:F0}";
            _routeText.text = $"路线 R: {evt.Score * 0.35f:F0}";
            _speedText.text = $"竞速 C: {evt.Score * 0.15f:F0}";
            _forcedLandingText.gameObject.SetActive(evt.ForcedLanding);
            if (evt.ForcedLanding) _forcedLandingText.text = "⚠ 迫降";

            SaveRepository.UpdateLevelProgress(evt.LevelId, evt.Stars, evt.Score, evt.DurationMs);
        }
    }
}
