import { cn } from '@/lib/utils';

// 进度条：P6 要求文案可执行（「再快 4.2 秒即可 3 星」由页面计算传入）
export function ProgressBar({
  ratio,
  hint,
  className,
}: {
  ratio: number; // 0—1
  hint?: React.ReactNode;
  className?: string;
}) {
  const clamped = Math.min(1, Math.max(0, ratio));
  return (
    <div className={cn('w-full', className)}>
      <div
        className="h-2 w-full overflow-hidden rounded-pill bg-surface-2"
        role="progressbar"
        aria-valuenow={Math.round(clamped * 100)}
        aria-valuemin={0}
        aria-valuemax={100}
        aria-label="进度"
      >
        <div
          className="h-full rounded-pill bg-accent transition-[width] duration-300"
          style={{ width: `${clamped * 100}%` }}
        />
      </div>
      {hint && <p className="mt-1.5 text-xs text-fg-muted">{hint}</p>}
    </div>
  );
}
