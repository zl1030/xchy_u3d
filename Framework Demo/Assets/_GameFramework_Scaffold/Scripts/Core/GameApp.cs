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
            Debug.Log("[GameApp] Initializing Framework...");

            // 1. Initialize Platform Bridge
            PlatformBridge.Initialize();

            // 2. Initialize Asset Manager
            ResManager = gameObject.AddComponent<AssetManager>();

            // 3. Initialize Network Manager
            NetManager = gameObject.AddComponent<NetworkManager>();

            // 4. Initialize XLua (Wait for next frame to ensure everything is ready)
            StartCoroutine(InitLuaEnv());
        }

        private IEnumerator InitLuaEnv()
        {
            yield return null;
            LuaManager = gameObject.AddComponent<XLuaManager>();
            LuaManager.Initialize();
            Debug.Log("[GameApp] Framework Initialized.");
        }

        private void OnApplicationQuit()
        {
            if (NetManager != null) NetManager.Close();
            if (LuaManager != null) LuaManager.Dispose();
        }
    }
}
