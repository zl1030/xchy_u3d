using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameFramework
{
    public class Fsm<T> : IFsm<T> where T : class
    {
        private readonly string _name;
        private readonly T _owner;
        private readonly Dictionary<Type, FsmState<T>> _states;
        private readonly Dictionary<string, object> _datas;
        
        private FsmState<T> _currentState;
        private float _currentStateTime;
        private bool _isDestroyed;

        public Fsm(string name, T owner, params FsmState<T>[] states)
        {
            _name = name ?? string.Empty;
            _owner = owner;
            _states = new Dictionary<Type, FsmState<T>>();
            _datas = new Dictionary<string, object>();

            foreach (var state in states)
            {
                if (state == null) continue;
                Type type = state.GetType();
                if (_states.ContainsKey(type)) continue;
                _states.Add(type, state);
            }

            _currentState = null;
            _currentStateTime = 0f;
            _isDestroyed = false;
        }

        public string Name => _name;
        public string FullName => typeof(T).FullName + "." + _name;
        public T Owner => _owner;
        public int FsmStateCount => _states.Count;
        public bool IsRunning => _currentState != null;
        public bool IsDestroyed => _isDestroyed;
        public FsmState<T> CurrentState => _currentState;
        public float CurrentStateTime => _currentStateTime;

        public void Start<TState>() where TState : FsmState<T>
        {
            Start(typeof(TState));
        }

        public void Start(Type stateType)
        {
            if (IsRunning) return;
            FsmState<T> state = GetState(stateType);
            if (state == null) return;

            _currentState = state;
            _currentStateTime = 0f;
            _currentState.OnEnter(this);
        }

        public bool HasState<TState>() where TState : FsmState<T>
        {
            return _states.ContainsKey(typeof(TState));
        }

        public bool HasState(Type stateType)
        {
            return _states.ContainsKey(stateType);
        }

        public TState GetState<TState>() where TState : FsmState<T>
        {
            return GetState(typeof(TState)) as TState;
        }

        public FsmState<T> GetState(Type stateType)
        {
            if (_states.TryGetValue(stateType, out var state))
                return state;
            return null;
        }

        public void ChangeState<TState>() where TState : FsmState<T>
        {
            ChangeState(typeof(TState));
        }

        public void ChangeState(Type stateType)
        {
            if (_currentState == null) return;
            FsmState<T> state = GetState(stateType);
            if (state == null)
            {
                Debug.LogError($"[FSM] Cannot change to state {stateType.Name}");
                return;
            }

            _currentState.OnLeave(this, false);
            _currentStateTime = 0f;
            _currentState = state;
            _currentState.OnEnter(this);
        }

        public void Update(float elapseSeconds, float realElapseSeconds)
        {
            if (_currentState == null) return;
            _currentStateTime += elapseSeconds;
            _currentState.OnUpdate(this, elapseSeconds, realElapseSeconds);
        }

        public void Shutdown()
        {
            if (_currentState != null)
            {
                _currentState.OnLeave(this, true);
                _currentState = null;
                _currentStateTime = 0f;
            }

            foreach (var state in _states.Values)
            {
                state.OnDestroy(this);
            }
            
            _states.Clear();
            _datas.Clear();
            _isDestroyed = true;
        }

        // Blackboard
        public void SetData(string name, object data)
        {
            _datas[name] = data;
        }

        public object GetData(string name)
        {
            return _datas.TryGetValue(name, out var data) ? data : null;
        }

        public TData GetData<TData>(string name)
        {
            object data = GetData(name);
            return (TData)data;
        }

        public void RemoveData(string name)
        {
            _datas.Remove(name);
        }
    }
}