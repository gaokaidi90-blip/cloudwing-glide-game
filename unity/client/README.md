# 云翼滑翔 · Unity 客户端 C# 骨架

## 导入方式（一个人 3 步就能飞）

1. Unity Hub → New Project → 3D (URP) → Unity 2022 LTS
2. 将 `unity/client/Assets/Scripts/` 整个目录复制到新工程的 `Assets/Scripts/`
3. 打开默认场景 → 创建空 GameObject → Add Component → `GameBootstrap` → 按 Play

**GameBootstrap 会自动生成一切**：滑翔者剪影模型、地形、天空盒、风场粒子、航点环、光点、HUD、结算 UI、摄像机跟随。不需要手动创建任何 prefab 或拖拽任何引用。

切换关卡：Inspector 里改 `GameBootstrap` 的 `Start Level Id`（0—5 对应 6 关）。

输入方式：默认 `GamepadGyroInput`（手柄陀螺仪），如需键盘改 `InputController` 的 provider 为 `KeyboardInput`（W/S 俯仰、A/D 转向、空格振翼、E 紧急借力）。

**联网竞速模式**：Inspector 里勾选 `Networked Mode`，填入 `Server Host`（默认 127.0.0.1）和 `Server Port`（默认 9090）。启动时 `GameBootstrap` 自动连接 Netty 服务端，客户端只发 InputFrame（tilt/pitch/flap），收服务端 Frame 做插值渲染。服务端需先启动：`mvn clean package && java -jar target/race-server-1.0.0.jar 9090`。

## 目录结构

```
Assets/Scripts/
├── Common/
│   └── EventBus.cs              # 全局事件总线（解耦各层）
├── Input/
│   ├── IInputProvider.cs        # 输入抽象 + GamepadGyroInput + KeyboardInput
│   └── InputController.cs       # 输入驱动器（MonoBehaviour 桥接，每帧采集→喂物理）
├── Physics/
│   └── GliderPhysics.cs         # 滑翔物理（翼力/借力冷却/失速/迫降）
├── World/
│   ├── WindField.cs             # 风场系统（上升气流/顺风带/乱流/下降区）
│   ├── WindFieldVisualizer.cs   # 风场可视化（金色粒子柱/流线/暗色涡流）
│   ├── ParticlePrefabGenerator.cs # 粒子 prefab 运行时生成器
│   ├── TerrainGenerator.cs      # 地形运行时生成器（Perlin Noise 剪影地形）
│   └── ComfortSystem.cs         # 防眩晕舒适系统（FOV/抖动/虚拟笼）
├── Score/
│   └── ScoreSystem.cs           # 得分系统（三轨制）+ RatingCalculator
├── Level/
│   ├── LevelManager.cs          # 6 关定义 + 解锁规则 + 单局流程
│   └── LevelScripts.cs          # 6 关脚本（气流布局/航点/光点，按关卡设计脚本填充）
├── Data/
│   ├── ConfigLoader.cs          # 配置加载（flight/wind/score/comfort 四组）
│   └── SaveRepository.cs        # 本地存档（进度/库存/设置）
├── UI/
│   ├── HUDController.cs         # HUD（高度条/翼力/连击/航点/乱流警告/名次）
│   ├── HUDAutoBinder.cs         # HUD 运行时自动生成器（替代手动拖拽）
│   ├── SettlementUI.cs          # 结算界面（评级/星级/三轨分/迫降标记）
│   └── SettlementUIGenerator.cs # 结算 UI 运行时自动生成器
├── Net/
│   └── NetClient.cs             # 网络客户端 + 房间同步（8 人竞速）
└── Core/
    ├── GameBootstrap.cs         # ★ 一键启动器（挂载即飞，自动生成一切）
    ├── GameManager.cs           # 核心管理器（串联全部子系统）
    ├── GliderController.cs      # 滑翔者控制器（输入→物理→位移→得分）
    ├── GliderModelGenerator.cs  # 滑翔者模型运行时生成器（剪影轮廓）
    ├── SceneBootstrap.cs        # 场景启动器（加载关卡/生成环与光点/启动比赛）
    ├── RingTrigger.cs           # 航点环触发器（穿环得分+精准判定）
    └── OrbTrigger.cs            # 光点触发器（收集得分+连击）
```

## config.json 模板

```json
{
  "flight": { "mass": 80, "wingArea": 1.6, "clMax": 1.4, "stallAngle": 18, "pitchRate": 60, "glideRatioTarget": 12 },
  "wind": { "thermalRadius": 12, "thermalLift": 3, "thermalCap": 1000, "tailwindBoost": 6, "gustAmplitude": 0.4 },
  "score": { "orbValue": 100, "ringValue": 500, "centerBonus": 200, "riskRate": 1.5, "riskCap": 800, "comboWindow": 2.5 },
  "comfort": { "camRollMax": 15, "camRollDamp": 0.3, "fovBase": 60, "fovDelta": 8, "shakeAmp": 0.2, "vignetteSpeed": 0.5 }
}
```

## 分层约束

| 层 | 职责 | 关键模块 | 依赖 |
|---|---|---|---|
| 网络层 | Netty 通信 + Protobuf | NetClient, RoomSync | 不依赖业务层 |
| 业务层 | 滑翔物理/风场/得分/关卡 | GliderPhysics, WindField, ScoreSystem, LevelManager | 引用通用层接口 |
| 数据层 | 本地存档/配置 | SaveRepository, ConfigLoader | 不依赖业务层 |
| 通用层 | 输入/UI/事件 | IInputProvider, HUDController, EventBus | 被业务层引用 |

**禁止跨层调用**：业务层不直接 new 网络层；网络层通过 EventBus 回调注入结果。

## 已知问题

1. `NetClient` 骨架未实现实际 TCP/WebSocket 连接，联网竞速需接入 UnityWebSocket。
2. 滑翔者模型为运行时生成的临时剪影（胶囊+薄板），正式美术需用素材文档角色设计图交建模师替换。
3. 地形为 Perlin Noise 程序生成，正式关卡需美术团队按素材文档场景图细化。
4. `config.json` 可选——不放置时 `ConfigLoader` 使用代码内默认值。
