using System;
using System.Collections.Generic;

namespace GameFramework
{
    public interface IFsm<T> where T : class
    {
        string Name { get; }
        string FullName { get; }
        T Owner { get; }
        int FsmStateCount { get; }
        bool IsRunning { get; }
        bool IsDestroyed { get; }
        FsmState<T> CurrentState { get; }
        float CurrentStateTime { get; }

        void Start<TState>() where TState : FsmState<T>;
        void Start(Type stateType);
        bool HasState<TState>() where TState : FsmState<T>;
        bool HasState(Type stateType);
        TState GetState<TState>() where TState : FsmState<T>;
        FsmState<T> GetState(Type stateType);
        void ChangeState<TState>() where TState : FsmState<T>;
        void ChangeState(Type stateType);
        
        // 黑板数据 (Blackboard)
        void SetData(string name, object data);
        object GetData(string name);
        TData GetData<TData>(string name);
        void RemoveData(string name);
    }
}