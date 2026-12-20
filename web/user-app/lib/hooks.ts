'use client';

import { useQuery } from '@tanstack/react-query';
import { isForbidden } from '@/components/state/query-states';
import { LEVELS, LEVEL_THRESHOLDS, LEADERBOARD, STATS_RACE, STATS_SINGLE, WALLET, mockFetch } from './mock';

// 四态演示开关：URL 加 ?state=loading|empty|error|forbidden 可强制查看对应状态
export function useDemoState() {
  if (typeof window === 'undefined') return 'ready'; // 静态预渲染保护
  return new URLSearchParams(window.location.search).get('state') ?? 'ready';
}

type DemoState = 'loading' | 'empty' | 'error' | 'forbidden' | 'ready';

function useDemoQuery<T>(key: string, data: T | null, fallback: T | null = null) {
  const demo = useDemoState() as DemoState;
  return useQuery({
    queryKey: [key, demo],
    queryFn: async () => {
      if (demo === 'error') throw new Error('演示：接口 500');
      if (demo === 'forbidden') throw new Error('FORBIDDEN');
      if (demo === 'empty') return null;
      return mockFetch(data ?? fallback);
    },
    enabled: demo !== 'loading',
  });
}

export function useLevels() {
  const q = useDemoQuery('levels', LEVELS);
  const state: 'loading' | 'empty' | 'error' | 'forbidden' | 'ready' =
    q.isLoading ? 'loading' : q.isError ? (isForbidden(q.error) ? 'forbidden' : 'error') : !q.data ? 'empty' : 'ready';
  return { ...q, state, data: q.data ?? null };
}

export function useLevelThresholds(levelId: string) {
  const q = useDemoQuery(`thresholds:${levelId}`, LEVEL_THRESHOLDS[levelId] ?? null);
  const state: 'loading' | 'empty' | 'error' | 'forbidden' | 'ready' =
    q.isLoading ? 'loading' : q.isError ? (isForbidden(q.error) ? 'forbidden' : 'error') : !q.data ? 'empty' : 'ready';
  return { ...q, state, data: q.data ?? null };
}

export function useStats(mode: 'single' | 'race') {
  const q = useDemoQuery(`stats:${mode}`, mode === 'race' ? STATS_RACE : STATS_SINGLE);
  const state: 'loading' | 'empty' | 'error' | 'forbidden' | 'ready' =
    q.isLoading ? 'loading' : q.isError ? (isForbidden(q.error) ? 'forbidden' : 'error') : !q.data ? 'empty' : 'ready';
  return { ...q, state, data: q.data ?? null };
}

export function useLeaderboard() {
  const q = useDemoQuery('leaderboard', LEADERBOARD);
  const state: 'loading' | 'empty' | 'error' | 'forbidden' | 'ready' =
    q.isLoading ? 'loading' : q.isError ? (isForbidden(q.error) ? 'forbidden' : 'error') : !q.data ? 'empty' : 'ready';
  return { ...q, state, data: q.data ?? null };
}

export function useWallet() {
  const q = useDemoQuery('wallet', WALLET);
  const state: 'loading' | 'empty' | 'error' | 'forbidden' | 'ready' =
    q.isLoading ? 'loading' : q.isError ? (isForbidden(q.error) ? 'forbidden' : 'error') : !q.data ? 'empty' : 'ready';
  return { ...q, state, data: q.data ?? null };
}
