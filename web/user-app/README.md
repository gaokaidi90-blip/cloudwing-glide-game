# 云翼滑翔 · 用户端（P3 骨架与设计系统）

Next.js 14 App Router + TypeScript + Tailwind CSS + TanStack Query。
数据全部 mock，结构与 P2 契约（`docs/p2/openapi.yaml`）字段一致；联调时替换 `lib/hooks.ts` 的 queryFn 即可，页面零改动。

## 启动

```bash
cd web/user-app
npm install
npm run dev        # http://localhost:3000
npm run build      # 生产构建验证
```

## 四态演示

任意页面 URL 加查询参数强制查看对应状态：

- `?state=loading` 加载中（骨架屏）
- `?state=empty` 空状态
- `?state=error` 错误（可重试）
- `?state=forbidden` 无权限

## 目录说明

```
app/
  layout.tsx            根布局：Providers + 桌面顶部导航
  page.tsx              首页：品牌区（主视觉素材）/ 登录入口 / 赛季概览 / 公告
  levels/page.tsx       关卡：6 关纵向卡片、星级阈值、可执行进度文案
  me/stats/page.tsx     战绩：三轨分与权重、四维雷达、评级横向条形、趋势
  leaderboard/page.tsx  排行榜：三 tab、并列名次、自己吸底、cursor 分页
components/
  layout/               导航（桌面顶部 / 移动底部 Tab）、主题、深浅色
  ui/                   12 个基础组件：button input card badge stars progress
                        radar empty-state skeleton pagination modal toast
  state/                四态容器（加载 / 空 / 错误 / 无权限）
lib/
  mock.ts               mock 数据（字段名 = P2 契约）
  hooks.ts              TanStack Query 封装 + 四态判定
  utils.ts             Asia/Shanghai 时间格式化、时长格式化
```

## 设计系统

- token 全在 `app/globals.css`：颜色（主色 #1F3A5F / 强调 #3E6B9E / 警示 #C0504D / 成功 #4F7A5B）、字号、间距、圆角、阴影；`.dark` 一套深色，组件零硬编码色值。
- 意象：高空、云海、风的流线 —— 深蓝到冷白低饱和渐变，无霓虹、无玻璃拟态、无 3D 预览、无 HUD 复刻。
- 中文正文系统黑体；所有数字 `.num` 等宽 + 右对齐；图标 stroke 1.5 细线。
- 断点：375 / 768 / 1280 / 1600（tailwind.config.ts `screens`）。

## 环境与变量

见 `.env.example`（`NEXT_PUBLIC_API_BASE` 即契约中的 `{{API_BASE}}`）。

## 已知问题（P3 范围）

1. ECharts radar 图表在 P5 接入（`radar.tsx` 已留挂载点与固定轴序），当前以轴值图例呈现。
2. 趋势折线图同 P5 接入，当前为结构骨架。
3. 图片走相对路径 `../generated-images`，生产构建需改为 CDN 或 public 拷贝。
