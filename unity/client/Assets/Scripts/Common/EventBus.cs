using System;

namespace CloudWing.Common
{
    /// <summary>全局事件总线：解耦各层，业务层/UI 层只通过事件通信。</summary>
    public static class EventBus
    {
        private static readonly System.Collections.Generic.Dictionary<Type, System.Collections.Generic.List<Delegate>> _subs =
            new();

        public static void Subscribe<T>(Action<T> handler) where T : struct
        {
            var type = typeof(T);
            if (!_subs.TryGetValue(type, out var list))
                _subs[type] = list = new();
            list.Remove(handler);
            list.Add(handler);
        }

        public static void Unsubscribe<T>(Action<T> handler) where T : struct
        {
            if (_subs.TryGetValue(typeof(T), out var list)) list.Remove(handler);
        }

        public static void Publish<T>(in T evt) where T : struct
        {
            if (_subs.TryGetValue(typeof(T), out var list))
                foreach (var d in list.ToArray())
                    (d as Action<T>)?.Invoke(evt);
        }
    }
}
