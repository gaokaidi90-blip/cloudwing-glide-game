'use client';

import { useState } from 'react';
import { useLeaderboard } from '@/lib/hooks';
import { QueryStates } from '@/components/state/query-states';
import { Card, CardHeader } from '@/components/ui/card';
import { Badge } from '@/components/ui/badge';
import { CursorPagination } from '@/components/ui/pagination';
import { formatClock } from '@/lib/utils';
import { SEASON_INFO } from '@/lib/mock';

// 排行榜：总榜 / 赛季榜 / 好友榜；同分按时长升序；并列名次 1、1、3；异常成绩「审核中」不计名次
const TABS = [
  { key: 'total', label: '总榜' },
  { key: 'season', label: '赛季榜' },
  { key: 'friends', label: '好友榜' },
] as const;

export default function LeaderboardPage() {
  const [tab, setTab] = useState<(typeof TABS)[number]['key']>('season');
  const [page, setPage] = useState(1);
  const { state, data, refetch } = useLeaderboard();
  const PAGE_SIZE = 5;

  const items = data?.slice((page - 1) * PAGE_SIZE, page * PAGE_SIZE) ?? [];
  const meRow = data?.find((d) => d.playerId === 10086); // 自己所在行吸底常驻（P7）
  const hasMore = (data?.length ?? 0) > page * PAGE_SIZE;

  return (
    <div className="space-y-5 pt-6">
      <div>
        <h1 className="text-xl font-semibold">排行榜</h1>
        <p className="mt-1 text-xs text-fg-muted">规则：同分按时长升序 · 并列名次显示 1、1、3 · 异常成绩不计名次</p>
      </div>

      {/* 赛季榜顶部：剩余天数与清零日期 */}
      {tab === 'season' && (
        <Card>
          <div className="flex flex-wrap items-center justify-between gap-2">
            <div>
              <p className="text-xs text-fg-muted">本赛季</p>
              <p className="text-md font-semibold">{SEASON_INFO.season.name}</p>
            </div>
            <div className="text-right">
              <p className="text-xs text-fg-muted">剩余天数</p>
              <p className="num text-lg text-accent">{SEASON_INFO.season.remainingDays} 天</p>
              <p className="mt-0.5 text-xs text-fg-muted">积分清零：{SEASON_INFO.season.scoreClearAt.slice(0, 10)}</p>
            </div>
          </div>
        </Card>
      )}

      {/* Tab 筛选 */}
      <div className="flex gap-1 rounded-pill bg-surface-2 p-1">
        {TABS.map((t) => (
          <button
            key={t.key}
            onClick={() => { setTab(t.key); setPage(1); }}
            aria-pressed={tab === t.key}
            className={`rounded-pill px-4 py-1.5 text-sm ${tab === t.key ? 'bg-surface text-primary shadow-card' : 'text-fg-muted'}`}
          >
            {t.label}
          </button>
        ))}
      </div>

      <QueryStates
        state={state}
        onRetry={() => refetch()}
        emptyTitle="暂无排行数据"
        emptyDesc="该榜单还没有数据，成为第一个上榜的人吧。"
      >
        {data && (
          <Card>
            <CardHeader title={`${TABS.find((t) => t.key === tab)?.label} · 晨风草原 · 竞速`} subtitle="30 秒轮询刷新，不做实时滚动" />
            <ul className="divide-y divide-border">
              {items.map((row) => (
                <li key={row.playerId} className="flex items-center gap-3 py-3">
                  <span className="num-l w-8 text-right text-sm text-fg-muted">{row.finishRank}</span>
                  <span className="flex-1 truncate text-sm">{row.nicknameMasked}</span>
                  {row.flagged ? (
                    <Badge tone="warning">审核中</Badge>
                  ) : (
                    <Badge tone={row.rating === 'S' ? 'gold' : row.rating === 'A' ? 'accent' : 'neutral'}>
                      {row.rating ?? '—'}
                    </Badge>
                  )}
                  <span className="num w-16 text-right text-sm">{formatClock(row.durationMs)}</span>
                  <span className="num w-14 text-right text-sm">{row.score}</span>
                </li>
              ))}
            </ul>

            {/* 自己所在行吸底常驻，即使不在当前页 */}
            {meRow && !items.some((r) => r.playerId === meRow.playerId) && (
              <div className="mt-2 flex items-center gap-3 border-t-2 border-accent py-3">
                <span className="num-l w-8 text-right text-sm text-accent">{meRow.finishRank}</span>
                <span className="flex-1 truncate text-sm text-accent">（我）{meRow.nicknameMasked}</span>
                <Badge tone="accent">{meRow.rating}</Badge>
                <span className="num w-16 text-right text-sm">{formatClock(meRow.durationMs)}</span>
                <span className="num w-14 text-right text-sm">{meRow.score}</span>
              </div>
            )}

            <CursorPagination
              hasMore={hasMore}
              loading={false}
              nextCursor={hasMore ? String(page + 1) : null}
              onLoadMore={(c) => c && setPage(Number(c))}
            />
          </Card>
        )}
      </QueryStates>
    </div>
  );
}
