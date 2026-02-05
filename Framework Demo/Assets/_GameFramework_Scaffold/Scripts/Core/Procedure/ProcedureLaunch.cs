using UnityEngine;
using System.Collections;

namespace GameFramework
{
    public class ProcedureLaunch : ProcedureBase
    {
        public override void OnEnter(IFsm<ProcedureManager> fsm)
        {
            base.OnEnter(fsm);
            Debug.Log("[Procedure] Launching Game...");

            // 1. 初始化平台
            PlatformBridge.Initialize();

            // 2. 初始化核心模块
            // 注册 Demo 专用的协议助手 (这里本应在业务层注册，为演示方便放在启动流程)
            GameApp.Instance.NetManager.SetProtocolHelper(new GameFramework.Demo.DemoNetworkHelper());

            // 3. 启动 Lua
            // 注意：我们把 XLua 的启动移到这里
            GameApp.Instance.StartCoroutine(InitLuaEnv(fsm));
        }

        private IEnumerator InitLuaEnv(IFsm<ProcedureManager> fsm)
        {
            yield return null;
            
            // 初始化 XLua
            GameApp.Instance.LuaManager.Initialize();
            
            // 进入下一个流程 (这里直接进 Main，实际项目可能进 CheckResource)
            Debug.Log("[Procedure] Launch Complete. Change to Main.");
            ChangeState<ProcedureMain>(fsm);
        }
    }
}