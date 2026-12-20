import { cn } from '@/lib/utils';

// 空状态：区分「没玩过」与「玩过但未达标」由 title/desc 传入
export function EmptyState({
  icon,
  title,
  desc,
  action,
  className,
  children,
}: {
  icon?: React.ReactNode;
  title: string;
  desc?: string;
  action?: React.ReactNode;
  className?: string;
  children?: React.ReactNode;
}) {
  return (
    <div className={cn('flex flex-col items-center justify-center px-6 py-12 text-center', className)}>
      {icon && <div className="mb-3 text-fg-muted/50">{icon}</div>}
      <p className="text-sm font-medium text-fg">{title}</p>
      {desc && <p className="mt-1 max-w-xs text-xs leading-relaxed text-fg-muted">{desc}</p>}
      {action && <div className="mt-4">{action}</div>}
      {children}
    </div>
  );
}

export function EmptyCloud({ className }: { className?: string }) {
  return (
    <EmptyState
      className={className}
      title="还没有飞行记录"
      desc="完成第一关「教学云谷」后，这里会展示你的战绩趋势。"
    >
      <span className="text-xs text-accent">前往关卡 →</span>
    </EmptyState>
  );
}

export function EmptyList({ className }: { className?: string }) {
  return (
    <EmptyState
      className={className}
      title="暂无数据"
      desc="换个筛选条件试试，或稍后再来看看。"
    />
  );
}
