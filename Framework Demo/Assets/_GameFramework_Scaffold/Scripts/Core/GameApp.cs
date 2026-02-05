using UnityEngine;
using System.Collections;

namespace GameFramework
{
    public class GameApp : MonoBehaviour
    {
        private static GameApp _instance;
        public static GameApp Instance { get { return _instance; } }

        public XLuaManager LuaManager { get; private set; }
        public NetworkManager NetManager { get; private set; }
        public AssetManager ResManager { get; private set; }
        public TimeManager TimeManager { get; private set; }
        public SoundManager SoundManager { get; private set; }
        public UIManager UIManager { get; private set; }
        public EventManager EventManager { get; private set; }
        public FsmManager FsmManager { get; private set; }
        public ProcedureManager ProcedureManager { get; private set; }

        private void Awake()
        {
            if (_instance != null)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);

            InitializeManagers();
        }

        private void InitializeManagers()
        {
            Debug.Log("[GameApp] 正在初始化框架...");

            // 1. 初始化平台桥接
            PlatformBridge.Initialize();

            // 2. 初始化全局事件系统
            EventManager = gameObject.AddComponent<EventManager>();

            // 3. 初始化资源管理器
            ResManager = gameObject.AddComponent<AssetManager>();

            // 4. 初始化网络管理器
            NetManager = gameObject.AddComponent<NetworkManager>();

            // 5. 初始化时间管理器
            TimeManager = gameObject.AddComponent<TimeManager>();

            // 6. 初始化音频管理器
            SoundManager = gameObject.AddComponent<SoundManager>();
            SoundManager.Initialize();

            // 7. 初始化 UI 管理器
            UIManager = gameObject.AddComponent<UIManager>();
            // 默认使用 UGUI，如果检测到 FairyGUI 包可切换
#if ENABLE_FAIRYGUI
            UIManager.SetAdapter(new FairyGUIAdapter());
#else
            UIManager.SetAdapter(new UGUIAdapter());
#endif

            // 8. 初始化 FSM 管理器 (纯 C# 类)
            FsmManager = new FsmManager();

            // 9. 初始化 XLua (仅添加组件，不立即初始化，由流程控制)
            LuaManager = gameObject.AddComponent<XLuaManager>();

            // 10. 初始化流程管理器 (接管游戏启动)
            ProcedureManager = gameObject.AddComponent<ProcedureManager>();
            ProcedureManager.Initialize(FsmManager, 
                new ProcedureLaunch(),
                new ProcedureChangeScene(),
                new ProcedureMain()
            );

            // 启动 Launch 流程
            ProcedureManager.StartProcedure<ProcedureLaunch>();
        }

        private void OnApplicationQuit()
        {
            if (NetManager != null) NetManager.Close();
            if (EventManager != null) EventManager.Cleanup();
            if (LuaManager != null) LuaManager.Dispose();
        }
    }
}