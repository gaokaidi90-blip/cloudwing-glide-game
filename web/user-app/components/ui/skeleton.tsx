import { cn } from '@/lib/utils';

// 骨架屏：加载中态专用，动画轻微，无闪烁
export function Skeleton({ className }: { className?: string }) {
  return <div className={cn('animate-pulse rounded-pill bg-surface-2', className)} />;
}

export function SkeletonCard() {
  return (
    <div className="card p-5">
      <Skeleton className="h-4 w-28" />
      <div className="mt-4 grid grid-cols-3 gap-3">
        <Skeleton className="h-10" />
        <Skeleton className="h-10" />
        <Skeleton className="h-10" />
      </div>
      <Skeleton className="mt-4 h-2 w-full" />
      <Skeleton className="mt-2 h-2 w-3/4" />
    </div>
  );
}

export function SkeletonList({ rows = 6, className }: { rows?: number; className?: string }) {
  return (
    <div className={cn('space-y-3', className)}>
      {Array.from({ length: rows }).map((_, i) => (
        <div key={i} className="card flex items-center gap-4 p-4">
          <Skeleton className="h-8 w-8 rounded-pill" />
          <div className="flex-1 space-y-2">
            <Skeleton className="h-3.5 w-1/2" />
            <Skeleton className="h-3 w-1/3" />
          </div>
          <Skeleton className="h-3.5 w-16" />
        </div>
      ))}
    </div>
  );
}
