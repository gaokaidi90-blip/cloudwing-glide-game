'use client';

import Link from 'next/link';
import { useWallet } from '@/lib/hooks';
import { QueryStates } from '@/components/state/query-states';
import { Button } from '@/components/ui/button';
import { Badge } from '@/components/ui/badge';
import { formatShanghai } from '@/lib/utils';

const ASSET = '../generated-images/A_3D_glider_game_title_screen_2026-12-16_10-38-33.png';

export default function HomePage() {
  const wallet = useWallet();

  return (
    <div className="space-y-8 pt-6">
      {/* 品牌区：主视觉素材（素材文档图 1），深蓝→冷白渐变，无霓虹无玻璃拟态 */}
      <section className="hero-gradient overflow-hidden rounded-card">
        <div className="relative">
          {/* eslint-disable-next-line @next/next/no-img-element */}
          <img
            src={ASSET}
            alt="云翼滑翔 · 风之航迹 主视觉"
            className="aspect-[16/9] w-full object-cover opacity-90 md:aspect-[21/9]"
          />
          <div className="absolute inset-0 bg-gradient-to-t from-primary/70 via-primary/20 to-transparent" />
          <div className="absolute inset-x-0 bottom-0 p-6 md:p-10">
            <h1 className="text-2xl font-semibold tracking-wide text-white md:text-3xl">云翼滑翔</h1>
            <p className="mt-1 text-sm text-white/80 md:text-base">风之航迹 · 读懂风的人，飞得最高</p>
          </div>
        </div>
      </section>

      {/* 登录入口 */}
      <section className="flex justify-center gap-3">
        <Link href="/login">
          <Button size="lg" className="w-full md:w-auto">登录 / 注册</Button>
        </Link>
        <Link href="/register">
          <Button size="lg" variant="secondary" className="w-full md:w-auto">创建账号</Button>
        </Link>
      </section>

      {/* 赛季概览 */}
      <section className="grid gap-4 md:grid-cols-3">
        <div className="card p-5">
          <p className="text-xs text-fg-muted">当前赛季</p>
          <p className="mt-1 text-md font-semibold text-fg">2026 冬季赛</p>
          <p className="mt-1 text-xs text-fg-muted">剩余 12 天 · 积分清零 2027-01-31</p>
        </div>
        <div className="card p-5">
          <p className="text-xs text-fg-muted">赛季积分（只用于排名，赛季末清零）</p>
          <p className="mt-1 num text-2xl text-accent">{wallet.data?.seasonScore ?? '—'}</p>
        </div>
        <div className="card p-5">
          <p className="text-xs text-fg-muted">成就点（永久，仅解锁称号）</p>
          <p className="mt-1 num text-2xl text-success">{wallet.data?.achievementPoint ?? '—'}</p>
        </div>
      </section>

      {/* 最新公告 */}
      <section>
        <h2 className="mb-3 text-md font-semibold">最新公告</h2>
        <QueryStates state={wallet.state} emptyTitle="暂无公告" className="card p-5">
          <ul className="divide-y divide-border">
            <li className="flex items-start justify-between gap-3 py-3">
              <div>
                <p className="text-sm font-medium">2026 冬季赛开启</p>
                <p className="mt-0.5 text-xs text-fg-muted">赛季积分自 2026-12-01 起累计，2027-01-31 23:59 清零并结算奖励。</p>
              </div>
              <Badge tone="accent">置顶</Badge>
            </li>
            <li className="flex items-start justify-between gap-3 py-3">
              <div>
                <p className="text-sm font-medium">兑换商店更新</p>
                <p className="mt-0.5 text-xs text-fg-muted">限时道具「金色风尘尾迹」上架 800 风币，2026-12-31 下架。</p>
              </div>
              <time className="text-xs text-fg-muted">{formatShanghai('2026-12-10T09:00:00+08:00')}</time>
            </li>
          </ul>
        </QueryStates>
      </section>
    </div>
  );
}
