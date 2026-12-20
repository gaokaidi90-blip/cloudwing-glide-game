'use client';

import Link from 'next/link';
import { usePathname } from 'next/navigation';

// 信息架构（P3 固定）：
// / 首页 · /levels 关卡 · /me/stats 战绩 · /leaderboard 排行榜 · /wallet 风币 · /store 兑换 · /me 个人信息
const NAV = [
  { href: '/', label: '首页', icon: HomeIcon },
  { href: '/levels', label: '关卡', icon: MountainIcon },
  { href: '/me/stats', label: '战绩', icon: GaugeIcon },
  { href: '/leaderboard', label: '排行榜', icon: PodiumIcon },
  { href: '/wallet', label: '风币', icon: CoinIcon },
  { href: '/store', label: '兑换', icon: StoreIcon },
];

export function SiteNav() {
  const pathname = usePathname();

  return (
    <>
      {/* 桌面端顶部导航（≥768px） */}
      <header className="sticky top-0 z-40 hidden border-b border-border bg-surface/90 backdrop-blur-[2px] md:block">
        <div className="mx-auto flex h-14 w-full max-w-[1280px] items-center justify-between px-8">
          <Link href="/" className="flex items-center gap-2 text-primary">
            <GliderIcon />
            <span className="text-md font-semibold tracking-wide">云翼滑翔</span>
            <span className="text-sm text-fg-muted">风之航迹</span>
          </Link>
          <nav aria-label="主导航" className="flex items-center gap-1">
            {NAV.map(({ href, label, icon: Icon }) => {
              const active = pathname === href || (href !== '/' && pathname.startsWith(href));
              return (
                <Link
                  key={href}
                  href={href}
                  aria-current={active ? 'page' : undefined}
                  className={`flex items-center gap-1.5 rounded-pill px-3 py-1.5 text-sm transition-colors ${
                    active ? 'bg-surface-2 text-primary' : 'text-fg-muted hover:text-fg'
                  }`}
                >
                  <Icon className="h-4 w-4" strokeWidth={1.5} />
                  {label}
                </Link>
              );
            })}
          </nav>
        </div>
      </header>

      {/* 移动端底部 Tab（<768px），固定吸底、高亮当前页 */}
      <nav
        aria-label="底部导航"
        className="fixed inset-x-0 bottom-0 z-40 flex h-14 border-t border-border bg-surface md:hidden"
      >
        {NAV.map(({ href, label, icon: Icon }) => {
          const active = pathname === href || (href !== '/' && pathname.startsWith(href));
          return (
            <Link
              key={href}
              href={href}
              aria-current={active ? 'page' : undefined}
              className={`flex flex-1 flex-col items-center justify-center gap-0.5 text-[11px] ${
                active ? 'text-primary' : 'text-fg-muted'
              }`}
            >
              <Icon className="h-[18px] w-[18px]" strokeWidth={1.5} />
              {label}
            </Link>
          );
        })}
      </nav>
    </>
  );
}

/* 细线图标（stroke 1.5，非填充）—— 与素材文档「无繁复 UI」一致 */
type IconProps = { className?: string; strokeWidth?: number };
const base = (strokeWidth = 1.5): IconProps => ({ strokeWidth });

function GliderIcon({ className }: IconProps) {
  return (
    <svg className={className} viewBox="0 0 24 24" fill="none" stroke="currentColor" {...base()}>
      <path d="M2 12c6-5 14-5 20 0-6 1-14 1-20 0Z" />
      <path d="M12 12v9M8 21h8" />
    </svg>
  );
}
function HomeIcon({ className }: IconProps) {
  return (
    <svg className={className} viewBox="0 0 24 24" fill="none" stroke="currentColor" {...base()}>
      <path d="M3 11l9-7 9 7v9a1 1 0 0 1-1 1h-5v-6h-6v6H4a1 1 0 0 1-1-1v-9Z" />
    </svg>
  );
}
function MountainIcon({ className }: IconProps) {
  return (
    <svg className={className} viewBox="0 0 24 24" fill="none" stroke="currentColor" {...base()}>
      <path d="M2 20l7-12 4 7 2-3 7 8H2Z" />
    </svg>
  );
}
function GaugeIcon({ className }: IconProps) {
  return (
    <svg className={className} viewBox="0 0 24 24" fill="none" stroke="currentColor" {...base()}>
      <path d="M4 18a8 8 0 1 1 16 0" />
      <path d="M12 14l4-4" />
    </svg>
  );
}
function PodiumIcon({ className }: IconProps) {
  return (
    <svg className={className} viewBox="0 0 24 24" fill="none" stroke="currentColor" {...base()}>
      <path d="M4 20V10M9 20V6M14 20v-5M19 20v-8" />
      <path d="M2 20h20" />
    </svg>
  );
}
function CoinIcon({ className }: IconProps) {
  return (
    <svg className={className} viewBox="0 0 24 24" fill="none" stroke="currentColor" {...base()}>
      <circle cx="12" cy="12" r="8.5" />
      <path d="M12 7.5v9M9.5 10h4a1.6 1.6 0 0 1 0 3.2h-3a1.6 1.6 0 0 0 0 3.2h4" />
    </svg>
  );
}
function StoreIcon({ className }: IconProps) {
  return (
    <svg className={className} viewBox="0 0 24 24" fill="none" stroke="currentColor" {...base()}>
      <path d="M4 9l1.5-5h13L20 9M4 9h16M4 9l1 11h14l1-11" />
      <path d="M9 13h6" />
    </svg>
  );
}
