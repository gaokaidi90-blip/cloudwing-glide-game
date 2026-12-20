using UnityEngine;

namespace CloudWing.UI
{
    /// <summary>HUD：高度条、速度、翼力条与冷却、光点连击、航点进度、乱流警告、名次。
    /// 防眩晕：默认第三人称追尾，舒适视角可选（肩后/第一人称/分段转向/虚拟笼）。</summary>
    public class HUDController : MonoBehaviour
    {
        [Header("Bindings")]
        [SerializeField] private RectTransform altitudeBar;
        [SerializeField] private RectTransform speedText;
        [SerializeField] private RectTransform wingForceBar;
        [SerializeField] private RectTransform cooldownBar;
        [SerializeField] private RectTransform comboText;
        [SerializeField] private RectTransform ringProgress;
        [SerializeField] private RectTransform turbulenceWarn;
        [SerializeField] private RectTransform rankText;

        private void Update()
        {
            var physics = CloudWing.Core.GameManager.Instance?.Physics;
            var score = CloudWing.Core.GameManager.Instance?.Score;
            if (physics == null) return;

            // 高度条：安全线以下变红
            altitudeBar.sizeDelta = new Vector2(altitudeBar.sizeDelta.x,
                Mathf.Clamp01(physics.Altitude / 500f) * 200f);
            altitudeBar.GetComponent<UnityEngine.UI.Image>().color =
                physics.Altitude < physics.SafeAltitudeLine
                    ? new Color(0.75f, 0.31f, 0.30f) // 警示 #C0504D
                    : new Color(0.31f, 0.48f, 0.36f); // 成功 #4F7A5B

            // 翼力条 + 冷却
            wingForceBar.sizeDelta = new Vector2(wingForceBar.sizeDelta.x,
                Mathf.Clamp01(physics.WingForce / 100f) * 40f);
            cooldownBar.sizeDelta = new Vector2(cooldownBar.sizeDelta.x,
                (1f - physics.FlapCooldown / 2f) * 40f);

            // 速度
            speedText.text = physics.Velocity.magnitude.ToString("F1");

            // 连击
            comboText.text = score != null && score.RingsPassed > 0
                ? $"×{score.RingsPassed}" : "";

            // 乱流警告
            turbulenceWarn.gameObject.SetActive(physics.TurbulenceAmp > 0f);
        }

        public void SetRank(int rank) => rankText.text = $"#{rank}";
    }
}
