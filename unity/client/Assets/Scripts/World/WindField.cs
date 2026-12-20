using System.Collections.Generic;
using UnityEngine;

namespace CloudWing.World
{
    public enum WindElementKind { ThermalColumn, TailwindBand, DownZone, TurbulenceCloud }

    /// <summary>风场要素：上升气流柱（金色粒子柱）/ 顺风带（流线）/ 下降区（背风）/ 乱流乌云（暗色涡流）。</summary>
    public class WindElement
    {
        public WindElementKind Kind;
        public Bounds Zone;              // 影响区域
        public float Strength;           // 0—1
        public float ThermalRadius = 12f;// thermalRadius（配置中心 wind 组）
        public float ThermalLift = 3f;   // thermalLift m/s
        public float ThermalCap = 1000f; // thermalCap：气流利用得分上限
        public float TailwindBoost = 6f; // tailwindBoost m/s
        public float GustAmplitude = 0.4f; // gustAmplitude：乱流扰动幅度
    }

    /// <summary>风场系统：进入气流自动获得升力/增速；乱流扰动姿态并扣分。
    /// 气流布局由服务端同一随机种子确定性生成（联网竞速公平前提），单人关用关卡脚本布局。</summary>
    public class WindField
    {
        private readonly List<WindElement> _elements = new();

        public void SetElements(IEnumerable<WindElement> elements) => _elements.ClearFrom(elements);

        public void Tick(GlideState state, float dt, out WindElement hit)
        {
            hit = null;
            foreach (var e in _elements)
            {
                if (!e.Zone.Contains(state.Position)) continue;
                switch (e.Kind)
                {
                    case WindElementKind.ThermalColumn:
                        state.Altitude += e.ThermalLift * e.Strength * dt;
                        state.WingForce = Mathf.Min(100f, state.WingForce + dt * 4f); // 气流缓慢补翼力
                        state.ThermalScore += e.ThermalLift * e.Strength * dt * 20f; // 每秒+20，上限1000
                        break;
                    case WindElementKind.TailwindBand:
                        state.Speed += e.TailwindBoost * e.Strength * dt;
                        break;
                    case WindElementKind.DownZone:
                        state.Altitude -= 8f * e.Strength * dt; // 高度快速流失，需提前借力或绕行
                        break;
                    case WindElementKind.TurbulenceCloud:
                        state.TurbulenceEntries++;
                        state.TurbulencePenalty += 300f;                 // 进入乱流扣分
                        state.TurbulenceAmp = e.GustAmplitude;          // 屏幕抖动上限由舒适系统裁剪
                        break;
                }
                hit = e;
            }
        }
    }

    /// <summary>滑翔状态快照：物理层写、业务层读，禁止反向依赖。</summary>
    public struct GlideState
    {
        public Vector3 Position;
        public float Altitude;
        public float Speed;
        public float WingForce;
        public float ThermalScore;
        public int TurbulenceEntries;
        public float TurbulencePenalty;
        public float TurbulenceAmp;
    }

    internal static class ListExt
    {
        public static void ClearFrom<T>(this List<T> list, IEnumerable<T> src)
        {
            list.Clear();
            list.AddRange(src);
        }
    }
}
