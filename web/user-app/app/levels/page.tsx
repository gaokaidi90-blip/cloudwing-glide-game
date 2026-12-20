'use client';

import Link from 'next/link';
import { useLevels } from '@/lib/hooks';
import { QueryStates } from '@/components/state/query-states';
import { Card } from '@/components/ui/card';
import { Stars, RatingBadge } from '@/components/ui/stars';
import { ProgressBar } from '@/components/ui/progress';
import { Badge } from '@/components/ui/badge';
import { Button } from '@/components/ui/button';
import { formatDuration, formatClock } from '@/lib/utils';
import { LEVEL_THRESHOLDS } from '@/lib/mock';

// 6 关：教学云谷 → 晨风草原 → 风车峡谷 → 雪山云海 → 雷暴边缘 → 星空之巅
export default function LevelsPage() {
  const { state, data, refetch } = useLevels();

  return (
    <div className="space-y-5 pt-6">
      <div>
        <h1 className="text-xl font-semibold">关卡进度</h1>
        <p className="mt-1 text-xs text-fg-muted">
          解锁规则：第 N 关需第 N-1 关 ≥1 星 · 评级 S=3 星 / A=2 星 / B=1 星 / C=0 星
        </p>
      </div>

      <QueryStates
        state={state}
        isEmpty={!data?.length}
        onRetry={() => refetch()}
        emptyTitle="还没有关卡数据"
        emptyDesc="关卡数据加载失败，请检查网络后重试。"
      >
        {/* 纵向卡片：6 关按序排列，375px 无横向滚动 */}
        <ol className="space-y-4">
          {data?.map((level, idx) => {
            const th = LEVEL_THRESHOLDS[level.levelId];
            const sMs = th ? Math.round(th.baseTimeMs * 0.85) : null; // S 需 ≤0.85 倍基准
            const aMs = th ? Math.round(th.baseTimeMs * 0.95) : null;
            const bMs = th ? Math.round(th.baseTimeMs * 1.05) : null;
            const bestMs = level.bestDurationMs;
            const ratio = bestMs && th ? Math.min(1, bestMs / th.baseTimeMs) : 0;
            const gapToS = bestMs != null && sMs != null ? ((bestMs - sMs) / 1000).toFixed(1) : null;
            return (
              <li key={level.levelId}>
                <Card>
                  {/* eslint-disable-next-line @next/next/no-img-element */}
                  <img
                    src={`../generated-images/${level.sceneImage}`}
                    alt={`${level.name}场景`}
                    className="mb-4 aspect-video w-full rounded-card object-cover"
                    loading="lazy"
                  />
                  <div className="flex flex-wrap items-start justify-between gap-3">
                    <div>
                      <p className="text-xs text-fg-muted">第 {idx + 1} 关</p>
                      <h2 className="text-md font-semibold">{level.name}</h2>
                      <div className="mt-1.5 flex items-center gap-2">
                        <Stars count={level.stars} />
                        {bestMs != null && <RatingBadge rating={level.stars >= 3 ? 'S' : level.stars >= 2 ? 'A' : level.stars >= 1 ? 'B' : 'C'} />}
                      </div>
                    </div>
                    <div className="text-right">
                      <p className="text-xs text-fg-muted">最佳分</p>
                      <p className="num text-lg">{level.bestScore ?? '—'}</p>
                      <p className="mt-1 text-xs text-fg-muted">最佳时间</p>
                      <p className="num text-lg">{formatDuration(bestMs)} 秒</p>
                    </div>
                  </div>

                  {/* 阈值展示（P6：星级阈值显示在卡片上） */}
                  <div className="mt-3 flex flex-wrap gap-1.5 text-xs">
                    {sMs != null && <Badge tone="gold">3 星 ≤ {formatClock(sMs)}</Badge>}
                    {aMs != null && <Badge tone="accent">2 星 ≤ {formatClock(aMs)}</Badge>}
                    {bMs != null && <Badge>1 星 ≤ {formatClock(bMs)}</Badge>}
                    {level.ghostReplayAvailable && <Badge tone="success">幽灵回放可下载</Badge>}
                  </div>

                  {/* 进度条 + 可执行文案（P6 重点：一眼看出差多少） */}
                  {level.unlocked && bestMs != null && th && (
                    <div className="mt-4">
                      <ProgressBar
                        ratio={ratio}
                        hint={
                          ratio <= 0.85 ? (
                            <span>已达 3 星条件，继续保持</span>
                          ) : (
                            <span>
                              再快 {gapToS} 秒即可 3 星（当前 {formatClock(bestMs)}）
                            </span>
                          )
                        }
                      />
                    </div>
                  )}

                  {!level.unlocked && (
                    <div className="mt-4 rounded-card border border-dashed border-border p-3">
                      <p className="text-xs text-warning">未解锁：{level.unlockCondition}</p>
                    </div>
                  )}

                  <div className="mt-4 flex justify-end">
                    {level.unlocked ? (
                      <Link href={`/levels/${level.levelId}`}>
                        <Button size="sm" variant="secondary">查看详情</Button>
                      </Link>
                    ) : (
                      <Button size="sm" variant="ghost" disabled>查看解锁条件</Button>
                    )}
                  </div>
                </Card>
              </li>
            );
          })}
        </ol>
      </QueryStates>
    </div>
  );
}
