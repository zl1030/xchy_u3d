using System;
using System.Collections.Generic;

namespace GameFramework
{
    public class FsmManager
    {
        private readonly Dictionary<string, object> _fsms;
        private readonly List<object> _tempFsms;

        public FsmManager()
        {
            _fsms = new Dictionary<string, object>();
            _tempFsms = new List<object>();
        }

        public IFsm<T> CreateFsm<T>(string name, T owner, params FsmState<T>[] states) where T : class
        {
            if (HasFsm<T>(name))
            {
                throw new Exception($"FSM {name} already exists.");
            }

            Fsm<T> fsm = new Fsm<T>(name, owner, states);
            _fsms.Add(fsm.FullName, fsm);
            return fsm;
        }

        public bool HasFsm<T>(string name) where T : class
        {
            return _fsms.ContainsKey(typeof(T).FullName + "." + name);
        }

        public IFsm<T> GetFsm<T>(string name) where T : class
        {
            if (_fsms.TryGetValue(typeof(T).FullName + "." + name, out var fsm))
            {
                return fsm as IFsm<T>;
            }
            return null;
        }

        public void DestroyFsm<T>(string name) where T : class
        {
            string fullName = typeof(T).FullName + "." + name;
            if (_fsms.TryGetValue(fullName, out var fsmObj))
            {
                // Reflection call Shutdown or cast
                // Here we know it is Fsm<T>
                ((Fsm<T>)fsmObj).Shutdown();
                _fsms.Remove(fullName);
            }
        }

        // 统一更新所有 FSM (可选，如果 FSM 是被动驱动则不需要)
        // 这里我们假设 FSM 是被外部(如 ProcedureManager) 驱动的
    }
}