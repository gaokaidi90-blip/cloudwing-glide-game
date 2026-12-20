using UnityEngine;

namespace CloudWing.Core
{
    /// <summary>滑翔者模型生成器：运行时用代码生成剪影轮廓滑翔者（临时模型）。
    /// 正式美术由建模师按素材文档角色设计图产出后替换。</summary>
    public static class GliderModelGenerator
    {
        public static GameObject Create(Vector3 position)
        {
            var go = new GameObject("Glider");
            go.transform.position = position;
            go.transform.rotation = Quaternion.Euler(0, 0, 0);

            // 身体：胶囊体剪影
            var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.transform.SetParent(go.transform, false);
            body.transform.localScale = new Vector3(0.5f, 0.8f, 0.3f);
            body.transform.localPosition = new Vector3(0, 0, 0);
            body.name = "Body";
            body.GetComponent<Renderer>().material.color = new Color(0.12f, 0.22f, 0.37f); // 主色 #1F3A5F

            // 翼面：两块薄板
            var leftWing = GameObject.CreatePrimitive(PrimitiveType.Cube);
            leftWing.transform.SetParent(go.transform, false);
            leftWing.transform.localScale = new Vector3(1.8f, 0.05f, 0.6f);
            leftWing.transform.localPosition = new Vector3(-1.0f, 0.1f, 0);
            leftWing.transform.localRotation = Quaternion.Euler(0, 0, 5f);
            leftWing.name = "LeftWing";
            leftWing.GetComponent<Renderer>().material.color = new Color(0.24f, 0.42f, 0.62f); // 强调 #3E6B9E

            var rightWing = GameObject.CreatePrimitive(PrimitiveType.Cube);
            rightWing.transform.SetParent(go.transform, false);
            rightWing.transform.localScale = new Vector3(1.8f, 0.05f, 0.6f);
            rightWing.transform.localPosition = new Vector3(1.0f, 0.1f, 0);
            rightWing.transform.localRotation = Quaternion.Euler(0, 0, -5f);
            rightWing.name = "RightWing";
            rightWing.GetComponent<Renderer>().material.color = new Color(0.24f, 0.42f, 0.62f);

            // 斗篷：薄板在身后
            var cape = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cape.transform.SetParent(go.transform, false);
            cape.transform.localScale = new Vector3(0.8f, 0.03f, 0.5f);
            cape.transform.localPosition = new Vector3(0, -0.2f, -0.4f);
            cape.transform.localRotation = Quaternion.Euler(-15f, 0, 0);
            cape.name = "Cape";
            cape.GetComponent<Renderer>().material.color = new Color(0.15f, 0.25f, 0.40f);

            // 添加组件
            go.AddComponent<CharacterController>();
            go.AddComponent<GliderController>();
            go.AddComponent<InputController>();

            // 配置 InputController 引用
            var input = go.GetComponent<InputController>();
            input.enabled = true;

            // 移除默认碰撞器（CharacterController 替代）
            var collider = go.GetComponent<Collider>();
            if (collider != null) Object.Destroy(collider);

            return go;
        }
    }
}
