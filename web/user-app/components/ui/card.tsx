import { cn } from '@/lib/utils';

export function Card({ className, ...props }: React.HTMLAttributes<HTMLDivElement>) {
  return <div className={cn('card p-5', className)} {...props} />;
}

export function CardHeader({ title, subtitle, right }: { title: string; subtitle?: string; right?: React.ReactNode }) {
  return (
    <div className="mb-4 flex items-start justify-between gap-3">
      <div>
        <h2 className="text-md font-semibold text-fg">{title}</h2>
        {subtitle && <p className="mt-0.5 text-xs text-fg-muted">{subtitle}</p>}
      </div>
      {right}
    </div>
  );
}

export function StatCell({ label, value, unit, delta }: { label: string; value: string | number; unit?: string; delta?: string }) {
  return (
    <div>
      <p className="text-xs text-fg-muted">{label}</p>
      <p className="mt-1 num text-lg text-fg">
        {value}
        {unit && <span className="ml-0.5 text-xs text-fg-muted">{unit}</span>}
      </p>
      {delta && <p className="mt-0.5 text-xs text-fg-muted">{delta}</p>}
    </div>
  );
}
