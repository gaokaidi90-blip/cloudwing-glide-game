import { cn } from '@/lib/utils';

// 星级 0—3：展示型，非装饰 —— 数值来自 P2 契约 levels[].stars
export function Stars({ count = 0, size = 16, className }: { count?: number; size?: number; className?: string }) {
  return (
    <div className={cn('flex items-center gap-0.5', className)} aria-label={`${count} 星`}>
      {[1, 2, 3].map((i) => (
        <svg
          key={i}
          viewBox="0 0 24 24"
          className={cn(i <= count && 'text-amber-400', i > count && 'text-border')}
          style={{ width: size, height: size }}
          fill="currentColor"
          stroke="none"
          aria-hidden={i > count}
        >
          <path d="M12 2.5l2.9 5.9 6.5.9-4.7 4.6 1.1 6.5L12 17.4l-5.8 3 1.1-6.5L2.6 9.3l6.5-.9L12 2.5Z" />
        </svg>
      ))}
    </div>
  );
}

// 评级 S/A/B/C 徽章
export function RatingBadge({ rating }: { rating: 'S' | 'A' | 'B' | 'C' | null }) {
  if (!rating) return <span className="text-xs text-fg-muted">未评级</span>;
  const tone = rating === 'S' ? 'gold' : rating === 'A' ? 'accent' : rating === 'B' ? 'neutral' : 'warning';
  return (
    <span
      className={cn(
        'inline-flex h-7 w-7 items-center justify-center rounded-pill text-sm font-bold',
        tone === 'gold' && 'bg-amber-400/20 text-amber-500',
        tone === 'accent' && 'bg-accent/15 text-accent',
        tone === 'neutral' && 'bg-surface-2 text-fg-muted',
        tone === 'warning' && 'bg-warning/10 text-warning',
      )}
      aria-label={`评级 ${rating}`}
    >
      {rating}
    </span>
  );
}
