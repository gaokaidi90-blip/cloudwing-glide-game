import type { Metadata, Viewport } from 'next';
import { Providers } from '@/components/layout/providers';
import { SiteNav } from '@/components/layout/site-nav';
import './globals.css';

export const metadata: Metadata = {
  title: '云翼滑翔 · 风之航迹',
  description: '3D 体感滑翔竞速 —— 玩家中心：战绩、关卡、排行榜与兑换',
};

export const viewport: Viewport = {
  width: 'device-width',
  initialScale: 1,
  themeColor: '#1F3A5F',
};

export default function RootLayout({ children }: { children: React.ReactNode }) {
  return (
    <html lang="zh-CN" suppressHydrationWarning>
      <body className="min-h-screen bg-bg text-fg antialiased">
        <Providers>
          {/* 桌面端顶部导航（≥768px 显示） */}
          <SiteNav />
          <main className="mx-auto w-full max-w-[1280px] px-4 md:px-8 pb-24 md:pb-10">{children}</main>
        </Providers>
      </body>
    </html>
  );
}
