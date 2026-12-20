using System.Collections.Generic;
using UnityEngine;
using CloudWing.World;
using CloudWing.Data;

namespace CloudWing.Level
{
    /// <summary>6 关脚本：每关定义气流布局、航点环位置、光点链、目标。
    /// 按游戏文档「六、关卡设计脚本」填充。联网竞速用相同 seed 确定性生成。</summary>
    public class LevelScript
    {
        public int LevelId;
        public string Name;
        public float GoldenPathMs;
        public List<WindElement> WindLayout = new();
        public List<RingData> Rings = new();
        public List<Vector3> Orbs = new();
        public float SafeAltitude = 60f;
        public float MaxDuration = 300f; // 5 分钟上限

        public struct RingData
        {
            public Vector3 Position;
            public float Radius;
            public bool IsFinal;
        }
    }

    public static class LevelScripts
    {
        public static LevelScript Load(int levelId)
        {
            return levelId switch
            {
                0 => BuildTutorialValley(),
                1 => BuildGrassland(),
                2 => BuildWindmillCanyon(),
                3 => BuildSnowSea(),
                4 => BuildThunderEdge(),
                5 => BuildStarPeak(),
                _ => BuildTutorialValley(),
            };
        }

        // ── 第0关：教学云谷 ──
        private static LevelScript BuildTutorialValley()
        {
            return new LevelScript
            {
                LevelId = 0,
                Name = "教学云谷",
                GoldenPathMs = 90000f,
                WindLayout = new List<WindElement>
                {
                    new() { Kind = WindElementKind.ThermalColumn, Zone = new Bounds(new Vector3(0, 100, 50), new Vector3(20, 40, 20)), Strength = 0.6f },
                },
                Rings = new List<RingData>
                {
                    new() { Position = new Vector3(0, 80, 30), Radius = 8f },
                    new() { Position = new Vector3(0, 90, 60), Radius = 8f },
                },
                Orbs = new List<Vector3>
                {
                    new(0, 85, 40), new(0, 88, 45), new(0, 90, 50),
                    new(0, 87, 55), new(0, 85, 58),
                },
                SafeAltitude = 50f,
                MaxDuration = 180f, // 教学关 3 分钟
            };
        }

        // ── 第1关：晨风草原 ──
        private static LevelScript BuildGrassland()
        {
            return new LevelScript
            {
                LevelId = 1,
                Name = "晨风草原",
                GoldenPathMs = 120000f,
                WindLayout = new List<WindElement>
                {
                    new() { Kind = WindElementKind.ThermalColumn, Zone = new Bounds(new Vector3(-15, 100, 80), new Vector3(16, 50, 16)), Strength = 0.7f }, // 风车后方上升气流
                    new() { Kind = WindElementKind.TailwindBand, Zone = new Bounds(new Vector3(0, 90, 120), new Vector3(30, 10, 40)), Strength = 0.8f }, // 河流顺风带
                    new() { Kind = WindElementKind.DownZone, Zone = new Bounds(new Vector3(20, 70, 100), new Vector3(20, 30, 20)), Strength = 0.5f }, // 云层下降区
                },
                Rings = new List<RingData>
                {
                    new() { Position = new Vector3(-10, 95, 60), Radius = 7f },
                    new() { Position = new Vector3(5, 90, 90), Radius = 7f },
                    new() { Position = new Vector3(0, 85, 130), Radius = 7f, IsFinal = true },
                },
                Orbs = new List<Vector3>
                {
                    new(-8, 92, 55), new(-5, 90, 65), new(0, 88, 70),
                    new(3, 87, 80), new(0, 86, 85), new(-2, 88, 95),
                    new(2, 87, 105), new(0, 85, 115),
                },
                SafeAltitude = 60f,
                MaxDuration = 240f,
            };
        }

        // ── 第2关：风车峡谷 ──
        private static LevelScript BuildWindmillCanyon()
        {
            return new LevelScript
            {
                LevelId = 2,
                Name = "风车峡谷",
                GoldenPathMs = 138000f,
                WindLayout = new List<WindElement>
                {
                    new() { Kind = WindElementKind.ThermalColumn, Zone = new Bounds(new Vector3(10, 120, 60), new Vector3(14, 60, 14)), Strength = 0.8f }, // 岩旁热气流
                    new() { Kind = WindElementKind.TurbulenceCloud, Zone = new Bounds(new Vector3(-5, 80, 100), new Vector3(20, 30, 20)), Strength = 0.6f }, // 乱流乌云带
                    new() { Kind = WindElementKind.TailwindBand, Zone = new Bounds(new Vector3(0, 100, 150), new Vector3(25, 8, 30)), Strength = 0.7f },
                },
                Rings = new List<RingData>
                {
                    new() { Position = new Vector3(10, 110, 40), Radius = 6f },
                    new() { Position = new Vector3(0, 95, 90), Radius = 6f },
                    new() { Position = new Vector3(5, 100, 140), Radius = 6f, IsFinal = true },
                },
                Orbs = new List<Vector3>
                {
                    new(8, 105, 35), new(12, 108, 50), new(5, 100, 70),
                    new(0, 95, 80), new(-3, 92, 95), new(2, 96, 110),
                    new(5, 98, 125), new(3, 99, 135),
                },
                SafeAltitude = 55f,
                MaxDuration = 270f,
            };
        }

        // ── 第3关：雪山云海 ──
        private static LevelScript BuildSnowSea()
        {
            return new LevelScript
            {
                LevelId = 3,
                Name = "雪山云海",
                GoldenPathMs = 156000f,
                WindLayout = new List<WindElement>
                {
                    new() { Kind = WindElementKind.DownZone, Zone = new Bounds(new Vector3(-10, 80, 60), new Vector3(30, 40, 30)), Strength = 0.7f }, // 冷空气下降区
                    new() { Kind = WindElementKind.ThermalColumn, Zone = new Bounds(new Vector3(15, 130, 100), new Vector3(12, 50, 12)), Strength = 0.5f }, // 稀少上升气流
                    new() { Kind = WindElementKind.TurbulenceCloud, Zone = new Bounds(new Vector3(0, 90, 140), new Vector3(18, 25, 18)), Strength = 0.5f }, // 强侧风
                },
                Rings = new List<RingData>
                {
                    new() { Position = new Vector3(-5, 100, 50), Radius = 6f },
                    new() { Position = new Vector3(10, 95, 90), Radius = 6f },
                    new() { Position = new Vector3(0, 90, 130), Radius = 6f },
                    new() { Position = new Vector3(5, 95, 170), Radius = 6f, IsFinal = true },
                },
                Orbs = new List<Vector3>
                {
                    new(-3, 98, 45), new(2, 95, 60), new(8, 92, 75),
                    new(5, 90, 85), new(0, 88, 100), new(-5, 90, 115),
                    new(3, 92, 125), new(0, 90, 140), new(2, 93, 155),
                    new(5, 94, 165), new(3, 95, 168),
                },
                SafeAltitude = 50f,
                MaxDuration = 300f,
            };
        }

        // ── 第4关：雷暴边缘 ──
        private static LevelScript BuildThunderEdge()
        {
            return new LevelScript
            {
                LevelId = 4,
                Name = "雷暴边缘",
                GoldenPathMs = 174000f,
                WindLayout = new List<WindElement>
                {
                    new() { Kind = WindElementKind.TurbulenceCloud, Zone = new Bounds(new Vector3(0, 90, 80), new Vector3(40, 40, 40)), Strength = 0.9f }, // 雷暴云外围
                    new() { Kind = WindElementKind.TailwindBand, Zone = new Bounds(new Vector3(10, 100, 120), new Vector3(20, 8, 50)), Strength = 0.9f }, // 强顺风带
                    new() { Kind = WindElementKind.DownZone, Zone = new Bounds(new Vector3(-10, 70, 140), new Vector3(20, 30, 20)), Strength = 0.6f }, // 出口下降区
                },
                Rings = new List<RingData>
                {
                    new() { Position = new Vector3(-10, 95, 50), Radius = 6f },
                    new() { Position = new Vector3(5, 90, 80), Radius = 6f },
                    new() { Position = new Vector3(15, 95, 110), Radius = 6f },
                    new() { Position = new Vector3(0, 85, 150), Radius = 6f, IsFinal = true },
                },
                Orbs = new List<Vector3>
                {
                    new(-8, 92, 45), new(-3, 88, 60), new(2, 90, 70),
                    new(8, 92, 85), new(12, 93, 100), new(8, 90, 115),
                    new(0, 88, 125), new(-5, 85, 135), new(0, 86, 145),
                    new(3, 87, 155),
                },
                SafeAltitude = 55f,
                MaxDuration = 300f,
            };
        }

        // ── 第5关：星空之巅 ──
        private static LevelScript BuildStarPeak()
        {
            return new LevelScript
            {
                LevelId = 5,
                Name = "星空之巅",
                GoldenPathMs = 198000f,
                WindLayout = new List<WindElement>
                {
                    new() { Kind = WindElementKind.ThermalColumn, Zone = new Bounds(new Vector3(-8, 140, 40), new Vector3(16, 60, 16)), Strength = 0.9f }, // 第1段上升气流柱群
                    new() { Kind = WindElementKind.ThermalColumn, Zone = new Bounds(new Vector3(8, 140, 40), new Vector3(16, 60, 16)), Strength = 0.9f },
                    new() { Kind = WindElementKind.TurbulenceCloud, Zone = new Bounds(new Vector3(0, 90, 100), new Vector3(30, 30, 30)), Strength = 0.8f }, // 第3段乱流云墙
                    new() { Kind = WindElementKind.TailwindBand, Zone = new Bounds(new Vector3(0, 100, 160), new Vector3(30, 8, 40)), Strength = 0.9f }, // 最后直道顺风带
                },
                Rings = new List<RingData>
                {
                    new() { Position = new Vector3(-5, 130, 30), Radius = 5f },
                    new() { Position = new Vector3(5, 125, 70), Radius = 5f },
                    new() { Position = new Vector3(0, 90, 130), Radius = 5f, IsFinal = true },
                },
                Orbs = new List<Vector3>
                {
                    new(-6, 135, 25), new(-3, 138, 35), new(0, 140, 42),
                    new(3, 138, 50), new(6, 135, 58), new(8, 130, 65),
                    new(5, 125, 75), new(0, 120, 82), new(-5, 115, 90),
                    new(-2, 100, 105), new(2, 95, 115), new(0, 92, 125),
                },
                SafeAltitude = 50f,
                MaxDuration = 300f,
            };
        }
    }
}
