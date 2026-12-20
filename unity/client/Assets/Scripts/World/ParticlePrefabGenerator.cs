using UnityEngine;

namespace CloudWing.World
{
    /// <summary>粒子 prefab 生成器：运行时生成上升气流/顺风带/乱流/下降区四个 ParticleSystem prefab。
    /// 替代手动创建 prefab。</summary>
    public static class ParticlePrefabGenerator
    {
        public static ParticleSystem CreateThermal(Vector3 position, float radius)
        {
            var go = new GameObject("ThermalColumn");
            go.transform.position = position;
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.startColor = new Color(1f, 0.84f, 0f, 0.3f); // 金色
            main.startSize = 0.5f;
            main.startLifetime = 8f;
            main.maxParticles = 200;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            var emission = ps.emission;
            emission.rateOverTime = 30f;
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.radius = radius;
            shape.angle = 5f;
            var vel = ps.velocityOverLifetime;
            vel.enabled = true;
            vel.y = new ParticleSystem.MinMaxCurve(2f, 5f); // 向上飘
            return ps;
        }

        public static ParticleSystem CreateTailwind(Vector3 position, float length)
        {
            var go = new GameObject("TailwindBand");
            go.transform.position = position;
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.startColor = new Color(0.5f, 0.8f, 1f, 0.2f); // 冷蓝
            main.startSize = 0.3f;
            main.startLifetime = 3f;
            main.maxParticles = 150;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            var emission = ps.emission;
            emission.rateOverTime = 20f;
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(length, 1f, 2f);
            var vel = ps.velocityOverLifetime;
            vel.enabled = true;
            vel.z = new ParticleSystem.MinMaxCurve(8f, 14f); // 向前流
            return ps;
        }

        public static ParticleSystem CreateTurbulence(Vector3 position, float radius)
        {
            var go = new GameObject("TurbulenceCloud");
            go.transform.position = position;
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.startColor = new Color(0.15f, 0.1f, 0.2f, 0.5f); // 暗色
            main.startSize = 1.5f;
            main.startLifetime = 6f;
            main.maxParticles = 100;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            var emission = ps.emission;
            emission.rateOverTime = 15f;
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = radius;
            var noise = ps.noise;
            noise.enabled = true;
            noise.strength = 0.5f;
            noise.frequency = 0.5f;
            return ps;
        }

        public static ParticleSystem CreateDownZone(Vector3 position, float radius)
        {
            var go = new GameObject("DownZone");
            go.transform.position = position;
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.startColor = new Color(0.3f, 0.35f, 0.45f, 0.2f);
            main.startSize = 0.4f;
            main.startLifetime = 4f;
            main.maxParticles = 80;
            var emission = ps.emission;
            emission.rateOverTime = 10f;
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = radius;
            var vel = ps.velocityOverLifetime;
            vel.enabled = true;
            vel.y = new ParticleSystem.MinMaxCurve(-3f, -1f); // 下沉
            return ps;
        }
    }
}
