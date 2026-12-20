'use client';

import { useEffect, useRef } from 'react';

// 雷达容器：外壳由本组件渲染，ECharts radar 图由 P5 注入（懒加载 echarts/core）
// 四轴顺序固定不可变：读风效率 / 路线精准 / 能量管理 / 借力效率
export const RADAR_AXES = ['读风效率', '路线精准', '能量管理', '借力效率'] as const;

export function RadarContainer({
  values, // 0—100，四值，顺序与 RADAR_AXES 一致
  size = 280,
  className,
}: {
  values: number[];
  size?: number;
  className?: string;
}) {
  const ref = useRef<HTMLDivElement>(null);

  useEffect(() => {
    // P5 阶段在此动态 import echarts/core 并 init radar；
    // 骨架期占位，四态由外层 QueryStates 控制
    if (!ref.current) return;
  }, []);

  return (
    <div className={className}>
      <div ref={ref} style={{ width: '100%', height: size }} className="mx-auto" />
      {/* 375px 下轴标签不重叠：容器固定高度 + 下方图例双保险 */}
      <ul className="mt-2 flex justify-center gap-4 text-xs text-fg-muted">
        {RADAR_AXES.map((axis, i) => (
          <li key={axis} className="flex items-center gap-1">
            <span className="h-1.5 w-1.5 rounded-full bg-accent" />
            {axis}
            <span className="num-l text-fg">{values[i] ?? '—'}</span>
          </li>
        ))}
      </ul>
    </div>
  );
}
