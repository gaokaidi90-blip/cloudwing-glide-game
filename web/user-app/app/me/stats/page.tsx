'use client';

import { useState } from 'react';
import { useStats } from '@/lib/hooks';
import { QueryStates } from '@/components/state/query-states';
import { Card, CardHeader, StatCell } from '@/components/ui/card';
import { RadarContainer } from '@/components/ui/radar';
import { ProgressBar } from '@/components/ui/progress';
import { Badge } from '@/components/ui/badge';
import { Stars } from '@/components/ui/stars';
import { Button } from '@/components/ui/button';
import { formatDuration } from '@/lib/utils';

// 战绩汇总：概要卡 / 三轨分与权重 / 四维雷达 / 近 30 天趋势 / 评级分布（横向条形，不用饼图）
export default function StatsPage() {
  const [mode, setMode] = useState<'single' | 'race'>('single');
  const { state, data, refetch } = useStats(mode);

  return (
    <div className="space-y-5 pt-6">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <h1 className="text-xl font-semibold">战绩汇总</h1>
        <div className="flex gap-1 rounded-pill bg-surface-2 p-1">
          {(['single', 'race'] as const).map((m) => (
            <button
              key={m}
              onClick={() => setMode(m)}
              aria-pressed={mode === m}
              className={`rounded-pill px-3 py-1 text-xs ${mode === m ? 'bg-surface text-primary shadow-card' : 'text-fg-muted'}`}
            >
              {m === 'single' ? '单人模式' : '竞速模式'}
            </button>
          ))}
        </div>
      </div>

      <QueryStates state={state} onRetry={() => refetch()} emptyTitle="还没有战绩数据" emptyDesc="完成一场对局后这里会显示三轨分与四维雷达。">
        {data && (
          <>
            {/* 概要卡 */}
            <Card>
              <CardHeader title="概要" subtitle="总场次与胜率按单人杯赛口径统计" />
              <div className="grid grid-cols-2 gap-4 md:grid-cols-4">
                <StatCell label="总场次" value={data.summary.totalRaces} unit="场" />
                <StatCell label="胜率" value={(data.summary.winRate * 100).toFixed(1)} unit="%" />
                <StatCell label="最佳时间·教学云谷" value={formatDuration(data.summary.bestTimes.level_01)} unit="秒" />
                <StatCell label="最佳时间·晨风草原" value={formatDuration(data.summary.bestTimes.level_02)} unit="秒" />
              </div>
            </Card>

            {/* 三轨分 + 加权总分（权重随模式切换同步变化） */}
            <Card>
              <CardHeader
                title="三轨得分"
                subtitle={`归一化 0—1000 · 权重 T ${data.tracks.weights.technique} / R ${data.tracks.weights.route} / C ${data.tracks.weights.speed}`}
              />
              <div className="space-y-3.5">
                {([
                  ['技巧 T', data.tracks.technique],
                  ['路线 R', data.tracks.route],
                  ['竞速 C', data.tracks.speed],
                ] as const).map(([label, value]) => (
                  <div key={label}>
                    <div className="mb-1 flex items-center justify-between text-xs">
                      <span className="text-fg-muted">{label}</span>
                      <span className="num-l text-fg">{value}</span>
                    </div>
                    <ProgressBar ratio={value / 1000} />
                  </div>
                ))}
                <div className="mt-4 flex items-center justify-between border-t border-border pt-3">
                  <span className="text-sm text-fg-muted">加权总分（0—1000）</span>
                  <span className="num text-xl text-primary">{data.tracks.weightedTotal}</span>
                </div>
              </div>
            </Card>

            {/* 四维雷达：轴序固定 */}
            <Card>
              <CardHeader title="四维雷达" subtitle="轴序固定：读风效率 / 路线精准 / 能量管理 / 借力效率" />
              <RadarContainer
                values={[data.radar.windReading, data.radar.routePrecision, data.radar.energyManagement, data.radar.powerEfficiency]}
              />
            </Card>

            {/* 评级分布：横向条形，不用饼图 */}
            <Card>
              <CardHeader title="评级分布" subtitle="按全部对局评级统计" />
              <div className="space-y-2.5">
                {(['S', 'A', 'B', 'C'] as const).map((r) => {
                  const max = Math.max(data.summary.ratingDistribution.S, data.summary.ratingDistribution.A, data.summary.ratingDistribution.B, data.summary.ratingDistribution.C, 1);
                  const v = data.summary.ratingDistribution[r];
                  return (
                    <div key={r} className="flex items-center gap-3">
                      <span className="w-6 text-center text-sm font-bold text-fg">{r}</span>
                      <div className="h-3 flex-1 overflow-hidden rounded-pill bg-surface-2">
                        <div className="h-full rounded-pill bg-accent" style={{ width: `${(v / max) * 100}%` }} />
                      </div>
                      <span className="num-l w-8 text-right text-sm text-fg">{v}</span>
                      <span className="w-10 text-right text-xs text-fg-muted">场</span>
                    </div>
                  );
                })}
              </div>
            </Card>

            {/* 近 30 天趋势 */}
            <Card>
              <CardHeader
                title="近 30 天趋势"
                subtitle="P5 将接入折线图（分数 / 时长 / 场次可切换），当前为结构骨架"
                right={
                  <div className="flex gap-1">
                    {(['score', 'duration', 'races'] as const).map((m) => (
                      <Badge key={m} tone="neutral">
                        {m === 'score' ? '分数' : m === 'duration' ? '时长' : '场次'}
                      </Badge>
                    ))}
                  </div>
                }
              />
              <div className="space-y-2">
                {data.trend.points.map((p) => (
                  <div key={p.date} className="flex items-center justify-between text-xs">
                    <span className="text-fg-muted">{p.date}</span>
                    <span className="num-l text-fg">{p.value}</span>
                  </div>
                ))}
              </div>
            </Card>
          </>
        )}
      </QueryStates>
    </div>
  );
}
