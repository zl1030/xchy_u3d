using System.Collections.Generic;

namespace GameFramework
{
    public abstract class FsmState<T> where T : class
    {
        public virtual void OnEnter(IFsm<T> fsm) { }
        public virtual void OnUpdate(IFsm<T> fsm, float elapseSeconds, float realElapseSeconds) { }
        public virtual void OnLeave(IFsm<T> fsm, bool isShutdown) { }
        public virtual void OnDestroy(IFsm<T> fsm) { }

        protected void ChangeState<TState>(IFsm<T> fsm) where TState : FsmState<T>
        {
            fsm.ChangeState<TState>();
        }
    }
}