using System;
using System.Collections.Generic;
using UnityEngine;
using XLua;

namespace GameFramework
{
    [LuaCallCSharp]
    public class EventManager : MonoBehaviour
    {
        // 简单的事件 ID 定义 (字符串或 Int)
        // 这里使用 Int 以获得更好的性能，实际项目可以使用 String Hash
        
        private Dictionary<int, Delegate> _events = new Dictionary<int, Delegate>();

        // 注册事件 (无参数)
        public void AddListener(int eventId, Action handler)
        {
            if (!_events.ContainsKey(eventId)) _events[eventId] = null;
            _events[eventId] = (Action)_events[eventId] + handler;
        }

        // 注册事件 (1个参数)
        public void AddListener<T>(int eventId, Action<T> handler)
        {
            if (!_events.ContainsKey(eventId)) _events[eventId] = null;
            _events[eventId] = (Action<T>)_events[eventId] + handler;
        }

        // 移除事件
        public void RemoveListener(int eventId, Action handler)
        {
            if (_events.ContainsKey(eventId))
            {
                _events[eventId] = (Action)_events[eventId] - handler;
                if (_events[eventId] == null) _events.Remove(eventId);
            }
        }

        public void RemoveListener<T>(int eventId, Action<T> handler)
        {
            if (_events.ContainsKey(eventId))
            {
                _events[eventId] = (Action<T>)_events[eventId] - handler;
                if (_events[eventId] == null) _events.Remove(eventId);
            }
        }

        // 触发事件 (无参数)
        public void Broadcast(int eventId)
        {
            if (_events.TryGetValue(eventId, out Delegate d))
            {
                if (d is Action action)
                {
                    action.Invoke();
                }
            }
        }

        // 触发事件 (1个参数)
        public void Broadcast<T>(int eventId, T arg1)
        {
            if (_events.TryGetValue(eventId, out Delegate d))
            {
                if (d is Action<T> action)
                {
                    action.Invoke(arg1);
                }
            }
        }
        
        // 清空所有事件
        public void Cleanup()
        {
            _events.Clear();
        }
    }
}