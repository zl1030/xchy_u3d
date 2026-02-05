using System;
using UnityEngine;

namespace GameFramework
{
    public class ProcedureManager : MonoBehaviour
    {
        private FsmManager _fsmManager;
        private IFsm<ProcedureManager> _procedureFsm;
        
        public IFsm<ProcedureManager> Fsm => _procedureFsm;
        public ProcedureBase CurrentProcedure => _procedureFsm?.CurrentState as ProcedureBase;

        public void Initialize(FsmManager fsmManager, params ProcedureBase[] procedures)
        {
            _fsmManager = fsmManager;
            _procedureFsm = _fsmManager.CreateFsm(this.GetType().Name, this, procedures);
        }

        public void StartProcedure<T>() where T : ProcedureBase
        {
            if (_procedureFsm == null)
            {
                Debug.LogError("[ProcedureManager] Not initialized.");
                return;
            }
            _procedureFsm.Start<T>();
        }

        public void StartProcedure(Type procedureType)
        {
            if (_procedureFsm == null) return;
            _procedureFsm.Start(procedureType);
        }

        private void Update()
        {
            if (_procedureFsm != null && !_procedureFsm.IsDestroyed)
            {
                // 使用 TimeManager 的时间 (如果已初始化)，否则使用 Time.deltaTime
                float dt = Time.deltaTime;
                float unscaledDt = Time.unscaledDeltaTime;
                
                if (GameApp.Instance != null && GameApp.Instance.TimeManager != null)
                {
                    dt = GameApp.Instance.TimeManager.DeltaTime;
                    unscaledDt = GameApp.Instance.TimeManager.UnscaledDeltaTime;
                }

                ((Fsm<ProcedureManager>)_procedureFsm).Update(dt, unscaledDt);
            }
        }

        private void OnDestroy()
        {
            if (_fsmManager != null)
            {
                _fsmManager.DestroyFsm<ProcedureManager>(this.GetType().Name);
            }
        }
    }
}