export function cn(...classes: Array<string | false | null | undefined>) {
  return classes.filter(Boolean).join(' ');
}

// ISO 8601 → Asia/Shanghai 展示（界面不出现时间戳裸值）
export function formatShanghai(iso: string | null | undefined, withDate = false): string {
  if (!iso) return '—';
  const d = new Date(iso);
  if (Number.isNaN(d.getTime())) return '—';
  const fmt = new Intl.DateTimeFormat('zh-CN', {
    timeZone: 'Asia/Shanghai',
    year: 'numeric',
    month: '2-digit',
    day: '2-digit',
    hour: '2-digit',
    minute: '2-digit',
    hour12: false,
    ...(withDate ? {} : { year: undefined, month: undefined, day: undefined }),
  });
  return fmt.format(d).replace(/\//g, '-');
}

// 时长毫秒 → 秒（保留 2 位小数），数字等宽
export function formatDuration(ms: number | null | undefined): string {
  if (ms == null) return '—';
  return (ms / 1000).toFixed(2);
}

export function formatClock(ms: number | null | undefined): string {
  if (ms == null) return '—';
  const totalSec = Math.floor(ms / 1000);
  const m = Math.floor(totalSec / 60);
  const s = totalSec % 60;
  return `${m}:${String(s).padStart(2, '0')}`;
}
