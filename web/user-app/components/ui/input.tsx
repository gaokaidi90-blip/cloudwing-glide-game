import { forwardRef } from 'react';

export interface InputProps extends React.InputHTMLAttributes<HTMLInputElement> {
  label?: string;
  hint?: string;
  error?: string;
}

// 表单错误与字段关联：aria-invalid + aria-describedby，键盘可达
export const Input = forwardRef<HTMLInputElement, InputProps>(function Input(
  { label, hint, error, id, className = '', ...rest },
  ref,
) {
  const fieldId = id || `f-${Math.random().toString(36).slice(2, 8)}`;
  const describedBy = [hint ? `${fieldId}-hint` : null, error ? `${fieldId}-err` : null]
    .filter(Boolean)
    .join(' ');
  return (
    <div className="w-full">
      {label && (
        <label htmlFor={fieldId} className="mb-1.5 block text-sm text-fg">
          {label}
        </label>
      )}
      <input
        id={fieldId}
        ref={ref}
        aria-invalid={error ? true : undefined}
        aria-describedby={describedBy || undefined}
        className={`h-11 w-full rounded-card border bg-surface px-3 text-fg placeholder:text-fg-muted/60 focus:border-accent focus:outline-none ${
          error ? 'border-warning' : 'border-border'
        } ${className}`}
        {...rest}
      />
      {hint && !error && (
        <p id={`${fieldId}-hint`} className="mt-1 text-xs text-fg-muted">
          {hint}
        </p>
      )}
      {error && (
        <p id={`${fieldId}-err`} role="alert" className="mt-1 text-xs text-warning">
          {error}
        </p>
      )}
    </div>
  );
});
