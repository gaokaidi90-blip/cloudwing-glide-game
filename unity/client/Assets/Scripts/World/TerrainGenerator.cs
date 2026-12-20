using UnityEngine;

namespace CloudWing.World
{
    /// <summary>地形生成器：运行时按关卡参数生成低多边形剪影地形。
    /// 教学云谷=缓坡丘陵，草原=风车+河流，峡谷=窄谷，雪山=雪峰，雷暴=暗云，星空=夜空。</summary>
    public static class TerrainGenerator
    {
        public static GameObject Generate(int levelId)
        {
            var go = new GameObject($"Terrain_L{levelId}");
            var mesh = new Mesh();
            var verts = new System.Collections.Generic.List<Vector3>();
            var tris = new System.Collections.Generic.List<int>();
            var cols = new System.Collections.Generic.List<Color>();

            var size = 200f;
            var segs = 40;
            var heightScale = levelId switch
            {
                0 => 5f,   // 教学云谷：缓坡
                1 => 8f,   // 晨风草原：起伏
                2 => 15f,  // 风车峡谷：窄谷
                3 => 20f,  // 雪山云海：高峰
                4 => 10f,  // 雷暴边缘：暗云
                5 => 3f,   // 星空之巅：平坦云海
                _ => 5f,
            };
            var baseColor = levelId switch
            {
                0 => new Color(0.45f, 0.55f, 0.35f), // 绿
                1 => new Color(0.35f, 0.50f, 0.25f), // 草原绿
                2 => new Color(0.55f, 0.35f, 0.25f), // 暖红岩壁
                3 => new Color(0.75f, 0.80f, 0.85f), // 雪白
                4 => new Color(0.20f, 0.18f, 0.25f), // 暗紫雷暴
                5 => new Color(0.08f, 0.10f, 0.20f), // 深蓝夜空
                _ => Color.gray,
            };

            // 生成网格
            for (int z = 0; z <= segs; z++)
            for (int x = 0; x <= segs; x++)
            {
                var px = (float)x / segs * size - size / 2f;
                var pz = (float)z / segs * size - size / 2f;
                var h = Mathf.PerlinNoise(px * 0.02f + levelId, pz * 0.02f) * heightScale;
                verts.Add(new Vector3(px, h, pz));
                cols.Add(baseColor);
            }

            for (int z = 0; z < segs; z++)
            for (int x = 0; x < segs; x++)
            {
                var a = z * (segs + 1) + x;
                var b = a + 1;
                var c = a + (segs + 1);
                var d = c + 1;
                tris.Add(a); tris.Add(c); tris.Add(b);
                tris.Add(b); tris.Add(c); tris.Add(d);
            }

            mesh.vertices = verts.ToArray();
            mesh.triangles = tris.ToArray();
            mesh.colors = cols.ToArray();
            mesh.RecalculateNormals();

            var mf = go.AddComponent<MeshFilter>();
            mf.mesh = mesh;
            var mr = go.AddComponent<MeshRenderer>();
            mr.material = new Material(Shader.Find("Standard"));
            mr.material.color = baseColor;

            return go;
        }

        /// <summary>天空盒：按关卡设置渐变色。</summary>
        public static void SetSkybox(int levelId)
        {
            var color = levelId switch
            {
                0 => new Color(0.9f, 0.85f, 0.7f), // 晨曦暖橙
                1 => new Color(0.8f, 0.7f, 0.5f), // 黄昏暖色
                2 => new Color(0.7f, 0.4f, 0.3f), // 峡谷黄昏
                3 => new Color(0.6f, 0.7f, 0.8f), // 冷蓝灰
                4 => new Color(0.15f, 0.12f, 0.2f), // 电蓝暗色
                5 => new Color(0.02f, 0.02f, 0.08f), // 深蓝夜空
                _ => Color.blue,
            };
            RenderSettings.skybox = new Material(Shader.Find("Skybox/Procedural"));
            RenderSettings.skybox.SetColor("_SkyTint", color);
            RenderSettings.skybox.SetFloat("_AtmosphereThickness", 1f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = color;
            RenderSettings.fogDensity = 0.008f;
        }
    }
}
