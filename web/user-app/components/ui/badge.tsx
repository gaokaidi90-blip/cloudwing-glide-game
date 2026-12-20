import { cn } from '@/lib/utils';

export type BadgeTone = 'neutral' | 'accent' | 'warning' | 'success' | 'gold';

const TONES: Record<BadgeTone, string> = {
  neutral: 'border-border bg-surface-2 text-fg-muted',
  accent: 'border-accent/30 bg-accent/10 text-accent',
  warning: 'border-warning/30 bg-warning/10 text-warning',
  success: 'border-success/30 bg-success/10 text-success',
  gold: 'border-amber-400/40 bg-amber-400/10 text-amber-600 dark:text-amber-300',
};

export function Badge({
  tone = 'neutral',
  children,
  className,
  ...rest
}: React.HTMLAttributes<HTMLSpanElement> & { tone?: BadgeTone }) {
  return (
    <span
      className={cn(
        'inline-flex items-center gap-1 rounded-pill border px-2 py-0.5 text-xs whitespace-nowrap',
        TONES[tone],
        className,
      )}
      {...rest}
    >
      {children}
    </span>
  );
}
