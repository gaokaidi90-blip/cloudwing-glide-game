using UnityEngine;

namespace CloudWing.World
{
    /// <summary>关卡装饰生成器：运行时按关卡脚本生成风车、雪峰、闪电、星空等装饰物。
    /// 替代手动摆放场景物件。</summary>
    public static class LevelDecorationGenerator
    {
        public static void GenerateDecor(int levelId, Transform root)
        {
            switch (levelId)
            {
                case 1: GenerateGrasslandDecor(root); break;
                case 2: GenerateCanyonDecor(root); break;
                case 3: GenerateSnowDecor(root); break;
                case 4: GenerateThunderDecor(root); break;
                case 5: GenerateStarDecor(root); break;
            }
        }

        /// <summary>晨风草原：风车 + 河流</summary>
        public static void GenerateGrasslandDecor(Transform root)
        {
            // 风车（3 座）
            for (int i = 0; i < 3; i++)
            {
                var windmill = CreateWindmill(new Vector3(-20 + i * 15, 0, 30 + i * 10));
                windmill.transform.SetParent(root, false);
            }
            // 河流（蓝色平面）
            var river = GameObject.CreatePrimitive(PrimitiveType.Plane);
            river.name = "River";
            river.transform.SetParent(root, false);
            river.transform.position = new Vector3(0, 0.1f, 100);
            river.transform.localScale = new Vector3(3f, 1f, 5f);
            river.GetComponent<Renderer>().material.color = new Color(0.2f, 0.4f, 0.6f, 0.5f);
        }

        /// <summary>风车峡谷：窄谷岩壁</summary>
        public static void GenerateCanyonDecor(Transform root)
        {
            // 两侧岩壁
            for (int side = -1; side <= 1; side += 2)
            {
                for (int i = 0; i < 8; i++)
                {
                    var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    wall.name = $"Wall_{side}_{i}";
                    wall.transform.SetParent(root, false);
                    wall.transform.position = new Vector3(side * (15 + i * 2f), 5 + i * 3f, 20 + i * 15);
                    wall.transform.localScale = new Vector3(4f, 10 + i * 2f, 6f);
                    wall.GetComponent<Renderer>().material.color = new Color(0.55f, 0.35f, 0.25f);
                }
            }
        }

        /// <summary>雪山云海：雪峰</summary>
        public static void GenerateSnowDecor(Transform root)
        {
            for (int i = 0; i < 5; i++)
            {
                var peak = GameObject.CreatePrimitive(PrimitiveType.Cone);
                peak.name = $"Peak_{i}";
                peak.transform.SetParent(root, false);
                peak.transform.position = new Vector3(-20 + i * 12, 15, 40 + i * 8);
                peak.transform.localScale = new Vector3(8f, 20f, 8f);
                peak.GetComponent<Renderer>().material.color = new Color(0.85f, 0.88f, 0.92f);
            }
            // 云海平面
            var cloudSea = GameObject.CreatePrimitive(PrimitiveType.Plane);
            cloudSea.name = "CloudSea";
            cloudSea.transform.SetParent(root, false);
            cloudSea.transform.position = new Vector3(0, 30, 80);
            cloudSea.transform.localScale = new Vector3(10f, 1f, 10f);
            cloudSea.GetComponent<Renderer>().material.color = new Color(0.9f, 0.92f, 0.95f, 0.4f);
        }

        /// <summary>雷暴边缘：闪电效果</summary>
        public static void GenerateThunderDecor(Transform root)
        {
            // 暗色云层
            for (int i = 0; i < 6; i++)
            {
                var cloud = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                cloud.name = $"StormCloud_{i}";
                cloud.transform.SetParent(root, false);
                cloud.transform.position = new Vector3(-15 + i * 8, 40 + i * 3f, 30 + i * 12);
                cloud.transform.localScale = new Vector3(15f, 8f, 15f);
                cloud.GetComponent<Renderer>().material.color = new Color(0.15f, 0.12f, 0.2f, 0.8f);
            }
            // 闪电（细长立方体，随机闪烁）
            var lightning = GameObject.CreatePrimitive(PrimitiveType.Cube);
            lightning.name = "Lightning";
            lightning.transform.SetParent(root, false);
            lightning.transform.position = new Vector3(0, 50, 80);
            lightning.transform.localScale = new Vector3(0.3f, 30f, 0.3f);
            var mat = new Material(Shader.Find("Standard"));
            mat.color = new Color(0.7f, 0.8f, 1f);
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", new Color(0.5f, 0.6f, 1f));
            lightning.GetComponent<Renderer>().material = mat;
            // 闪烁脚本
            lightning.AddComponent<LightningFlash>();
        }

        /// <summary>星空之巅：星环</summary>
        public static void GenerateStarDecor(Transform root)
        {
            // 星环（大圆环）
            var ring = GameObject.CreatePrimitive(PrimitiveType.Torus);
            ring.name = "StarRing";
            ring.transform.SetParent(root, false);
            ring.transform.position = new Vector3(0, 80, 100);
            ring.transform.localScale = new Vector3(30f, 30f, 30f);
            var mat = new Material(Shader.Find("Standard"));
            mat.color = new Color(0.8f, 0.7f, 0.3f);
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", new Color(0.6f, 0.5f, 0.1f));
            ring.GetComponent<Renderer>().material = mat;
            ring.AddComponent<SpinSlowly>();

            // 星星粒子
            for (int i = 0; i < 50; i++)
            {
                var star = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                star.name = $"Star_{i}";
                star.transform.SetParent(root, false);
                star.transform.position = new Vector3(
                    Random.Range(-80, 80), Random.Range(60, 150), Random.Range(-20, 120));
                star.transform.localScale = Vector3.one * Random.Range(0.3f, 1.5f);
                star.GetComponent<Renderer>().material.color = new Color(1f, 1f, 0.9f, 0.8f);
            }
        }

        private static GameObject CreateWindmill(Vector3 position)
        {
            var go = new GameObject("Windmill");
            go.transform.position = position;
            // 塔身
            var tower = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            tower.transform.SetParent(go.transform, false);
            tower.transform.localScale = new Vector3(1.5f, 4f, 1.5f);
            tower.transform.localPosition = new Vector3(0, 4f, 0);
            tower.GetComponent<Renderer>().material.color = new Color(0.6f, 0.5f, 0.35f);
            // 叶片（4 片）
            for (int i = 0; i < 4; i++)
            {
                var blade = GameObject.CreatePrimitive(PrimitiveType.Cube);
                blade.transform.SetParent(go.transform, false);
                blade.transform.localPosition = new Vector3(0, 8f, 0);
                blade.transform.localRotation = Quaternion.Euler(0, i * 90f, 0);
                blade.transform.localScale = new Vector3(0.3f, 4f, 0.1f);
                blade.transform.localPosition = new Vector3(Mathf.Cos(i * 90f * Mathf.Deg2Rad) * 2f, 8f, Mathf.Sin(i * 90f * Mathf.Deg2Rad) * 2f);
                blade.GetComponent<Renderer>().material.color = new Color(0.8f, 0.75f, 0.6f);
            }
            // 旋转脚本
            go.AddComponent<SpinSlowly>();
            return go;
        }
    }

    /// <summary>缓慢旋转（风车叶片/星环）</summary>
    public class SpinSlowly : MonoBehaviour
    {
        public float speed = 30f;
        private void Update() => transform.Rotate(0f, speed * Time.deltaTime, 0f);
    }

    /// <summary>闪电闪烁</summary>
    public class LightningFlash : MonoBehaviour
    {
        private float _nextFlash;
        private Renderer _renderer;
        private Material _mat;

        private void Start()
        {
            _renderer = GetComponent<Renderer>();
            _mat = _renderer.material;
        }

        private void Update()
        {
            if (Time.time < _nextFlash) return;
            _mat.SetColor("_EmissionColor", new Color(0.5f, 0.6f, 1f) * Random.Range(0.5f, 1.5f));
            _nextFlash = Time.time + Random.Range(2f, 6f);
        }
    }
}
