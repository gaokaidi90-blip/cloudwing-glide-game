using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace CloudWing.UI
{
    /// <summary>HUD 自动生成器：运行时用代码生成全部 HUD 元素，替代手动拖拽 RectTransform。
    /// 挂载到 Canvas 下的空 GameObject 上，调用 Generate() 即生成。</summary>
    public class HUDAutoBinder : MonoBehaviour
    {
        private Canvas _canvas;
        private GameObject _hudRoot;
        private Image _altitudeBar, _wingForceBar, _cooldownBar;
        private Text _speedText, _comboText, _rankText;
        private GameObject _turbulenceWarn;

        public void Generate(Canvas canvas)
        {
            _canvas = canvas;
            _hudRoot = new GameObject("HUD");
            _hudRoot.transform.SetParent(canvas.transform, false);

            // 安全区锚定：全屏拉伸
            var rt = _hudRoot.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            // ── 左侧：高度条 + 翼力条 ──
            var leftPanel = CreatePanel(rt, new Vector2(0, 0.3f), new Vector2(0.12f, 0.85f));
            _altitudeBar = CreateBar(leftPanel, "高度条", new Vector2(0.02f, 0.6f), new Vector2(0.08f, 0.75f), new Color(0.31f, 0.48f, 0.36f));
            _wingForceBar = CreateBar(leftPanel, "翼力条", new Vector2(0.02f, 0.15f), new Vector2(0.08f, 0.35f), new Color(0.24f, 0.42f, 0.62f));
            var cooldownBar = CreateBar(leftPanel, "冷却条", new Vector2(0.02f, 0.0f), new Vector2(0.08f, 0.1f), new Color(0.5f, 0.5f, 0.5f));
            _cooldownBar = cooldownBar;

            // ── 右上：速度 + 名次 ──
            var rightPanel = CreatePanel(rt, new Vector2(0.88f, 0.85f), new Vector2(1f, 1f));
            _speedText = CreateText(rightPanel, "速度", new Vector2(0.05f, 0.1f), new Vector2(0.9f, 0.5f), 20, TextAnchor.UpperRight);
            _rankText = CreateText(rightPanel, "名次", new Vector2(0.05f, 0.5f), new Vector2(0.9f, 0.9f), 16, TextAnchor.UpperRight);

            // ── 顶部中央：连击 ──
            _comboText = CreateText(rt, "连击", new Vector2(0.4f, 0.88f), new Vector2(0.6f, 0.95f), 24, TextAnchor.MiddleCenter);

            // ── 中央：乱流警告 ──
            _turbulenceWarn = CreatePanel(rt, new Vector2(0.3f, 0.4f), new Vector2(0.7f, 0.6f));
            _turbulenceWarn.GetComponent<Image>().color = new Color(0.75f, 0.31f, 0.30f, 0.15f);
            var warnText = CreateText(_turbulenceWarn, "乱流", new Vector2(0.3f, 0.3f), new Vector2(0.7f, 0.7f), 28, TextAnchor.MiddleCenter);
            warnText.color = new Color(0.75f, 0.31f, 0.30f);
            _turbulenceWarn.SetActive(false);
        }

        private static GameObject CreatePanel(Transform parent, Vector2 anchorMin, Vector2 anchorMax)
        {
            var go = new GameObject("Panel");
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            var img = go.AddComponent<Image>();
            img.color = new Color(0, 0, 0, 0.3f);
            return go;
        }

        private static Image CreateBar(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            var img = go.AddComponent<Image>();
            img.color = color;
            img.type = Image.Type.Filled;
            img.fillMethod = Image.FillMethod.Vertical;
            img.fillAmount = 1f;
            return img;
        }

        private static Text CreateText(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, int fontSize, TextAnchor anchor)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            var text = go.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = fontSize;
            text.alignment = anchor;
            text.color = Color.white;
            text.raycastTarget = false;
            return text;
        }

        public void UpdateHud(GlideState state, float maxAltitude = 500f)
        {
            if (_altitudeBar != null)
                _altitudeBar.fillAmount = Mathf.Clamp01(state.Altitude / maxAltitude);
            if (_wingForceBar != null)
                _wingForceBar.fillAmount = Mathf.Clamp01(state.WingForce / 100f);
            if (_speedText != null)
                _speedText.text = $"{(state.Speed):F1} m/s";
            if (_turbulenceWarn != null)
                _turbulenceWarn.SetActive(state.TurbulenceAmp > 0f);
        }
    }
}
