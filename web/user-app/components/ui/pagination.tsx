'use client';

import { Button } from './button';

// Cursor 分页器：滚动加载 + 加载更多，不做页码跳转（P7 规则）
export function CursorPagination({
  hasMore,
  loading,
  nextCursor,
  onLoadMore,
}: {
  hasMore: boolean;
  loading: boolean;
  nextCursor: string | null;
  onLoadMore: (cursor: string | null) => void;
}) {
  if (!hasMore && !loading) {
    return <p className="py-6 text-center text-xs text-fg-muted">没有更多了</p>;
  }
  return (
    <div className="flex justify-center py-6">
      <Button
        variant="secondary"
        loading={loading}
        disabled={!hasMore}
        onClick={() => onLoadMore(nextCursor)}
      >
        加载更多
      </Button>
    </div>
  );
}
