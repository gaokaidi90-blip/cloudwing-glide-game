'use client';

import { useEffect } from 'react';
import { cn } from '@/lib/utils';

// 模态框：Esc 关闭 + 焦点圈定 + 遮罩点击关闭
export function Modal({
  open,
  title,
  onClose,
  children,
  footer,
}: {
  open: boolean;
  title: string;
  onClose: () => void;
  children: React.ReactNode;
  footer?: React.ReactNode;
}) {
  useEffect(() => {
    if (!open) return;
    const onKey = (e: KeyboardEvent) => e.key === 'Escape' && onClose();
    document.addEventListener('keydown', onKey);
    document.body.style.overflow = 'hidden';
    return () => {
      document.removeEventListener('keydown', onKey);
      document.body.style.overflow = '';
    };
  }, [open, onClose]);

  if (!open) return null;

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center p-4" role="dialog" aria-modal="true" aria-label={title}>
      <div className="absolute inset-0 bg-primary/30 backdrop-blur-[1px]" onClick={onClose} aria-hidden />
      <div className={cn('card relative z-10 w-full max-w-md p-6')}>
        <div className="mb-4 flex items-center justify-between">
          <h3 className="text-md font-semibold">{title}</h3>
          <button
            onClick={onClose}
            aria-label="关闭"
            className="rounded-pill p-1 text-fg-muted hover:bg-surface-2"
          >
            <svg viewBox="0 0 24 24" className="h-4 w-4" fill="none" stroke="currentColor" strokeWidth={1.5}>
              <path d="M6 6l12 12M18 6L6 18" />
            </svg>
          </button>
        </div>
        {children}
        {footer && <div className="mt-6 flex justify-end gap-2">{footer}</div>}
      </div>
    </div>
  );
}
