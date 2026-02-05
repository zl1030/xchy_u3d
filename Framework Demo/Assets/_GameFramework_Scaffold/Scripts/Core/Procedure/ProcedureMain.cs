using UnityEngine;

namespace GameFramework
{
    public class ProcedureMain : ProcedureBase
    {
        public override void OnEnter(IFsm<ProcedureManager> fsm)
        {
            base.OnEnter(fsm);
            Debug.Log("[Procedure] Enter Main Game Loop.");

            // 1. 启动 XLua 的 Main 脚本
            // 如果还没启动过
            if (GameApp.Instance.LuaManager.LuaEnv != null)
            {
                GameApp.Instance.LuaManager.StartGame();
            }
        }

        public override void OnUpdate(IFsm<ProcedureManager> fsm, float elapseSeconds, float realElapseSeconds)
        {
            base.OnUpdate(fsm, elapseSeconds, realElapseSeconds);
            // 可以在这里处理一些全局的游戏逻辑，或者留空
        }
    }
}