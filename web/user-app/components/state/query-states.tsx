'use client';

import { SkeletonCard, SkeletonList } from '@/components/ui/skeleton';
import { EmptyState } from '@/components/ui/empty-state';
import { Button } from '@/components/ui/button';
import { cn } from '@/lib/utils';

// 每个页面必须具备的四种状态：加载中 / 空 / 错误 / 无权限
export type QueryState = 'loading' | 'empty' | 'error' | 'forbidden' | 'ready';

export function isForbidden(e: unknown): boolean {
  return e instanceof Error && e.message === 'FORBIDDEN';
}

export function QueryStates({
  state,
  isEmpty,
  onRetry,
  emptyTitle,
  emptyDesc,
  emptyAction,
  error,
  className,
  children,
}: {
  state: QueryState;
  isEmpty?: boolean;
  onRetry?: () => void;
  emptyTitle?: string;
  emptyDesc?: string;
  emptyAction?: React.ReactNode;
  error?: string;
  className?: string;
  children?: React.ReactNode;
}) {
  if (state === 'loading') {
    return <SkeletonList className={className} />;
  }
  if (state === 'forbidden') {
    return (
      <EmptyState
        className={cn('py-16', className)}
        title="无权限访问"
        desc="登录状态已失效或账号被限制，请重新登录后重试。"
        action={
          <a href="/login" className="text-sm text-accent underline-offset-2 hover:underline">
            去登录
          </a>
        }
      />
    );
  }
  if (state === 'error') {
    return (
      <EmptyState
        className={cn('py-16', className)}
        title="加载失败"
        desc={error || '网络异常或服务暂时不可用。'}
        action={
          onRetry && (
            <Button variant="secondary" size="sm" onClick={onRetry}>
              重试
            </Button>
          )
        }
      />
    );
  }
  if (state === 'empty' || isEmpty) {
    return (
      <EmptyState
        className={cn('py-16', className)}
        title={emptyTitle ?? '暂无数据'}
        desc={emptyDesc}
        action={emptyAction}
      />
    );
  }
  return <>{children}</>;
}
