using UnityEngine;
using XLua;
using System.IO;

namespace GameFramework
{
    public class XLuaManager : MonoBehaviour
    {
        public LuaEnv LuaEnv { get; private set; }
        private float _lastGCTime = 0;
        private const float GCInterval = 1.0f;

        public void Initialize()
        {
            LuaEnv = new LuaEnv();
            LuaEnv.AddLoader(CustomLoader);

            Debug.Log("[XLuaManager] LuaEnv Initialized.");
        }

        public void StartGame()
        {
            if (LuaEnv != null)
            {
                LuaEnv.DoString("require('main')");
            }
        }

        private byte[] CustomLoader(ref string filepath)
        {
            filepath = filepath.Replace('.', '/');

#if UNITY_EDITOR
            // 1. Editor Mode: Load directly from file system (Supports .lua extension)
            string[] searchPaths = new string[] {
                Application.dataPath + "/_GameFramework_Scaffold/Resources/Lua/", // Priority 1
                Application.dataPath + "/Resources/Lua/" // Priority 2
            };

            foreach (var root in searchPaths)
            {
                string fullPath = root + filepath + ".lua";
                if (File.Exists(fullPath))
                {
                    return File.ReadAllBytes(fullPath);
                }
            }
#else
            // 2. Runtime Mode (WebGL/Mobile): Load from AssetBundle (via AssetManager)
            // Note: In Phase 3 AssetManager implementation, we need to ensure it can load lua from AB.
            // For now, if we haven't built ABs, this will fail.
            // But since we are targeting "Scheme B" (AB), this is the correct path.
            
            // Temporary Fallback for simple testing without ABs (if Resources has .txt files)
            string resPath = "Lua/" + filepath;
            TextAsset file = Resources.Load<TextAsset>(resPath);
            if (file != null) return file.bytes;
#endif

            // TODO: Call AssetManager to load from AB
            // var abBytes = AssetManager.Instance.LoadLuaFromBundle(filepath);
            // if (abBytes != null) return abBytes;

            return null;
        }

        private void Update()
        {
            if (LuaEnv != null)
            {
                if (Time.time - _lastGCTime > GCInterval)
                {
                    LuaEnv.Tick();
                    _lastGCTime = Time.time;
                }
            }
        }

        public void Dispose()
        {
            if (LuaEnv != null)
            {
                // Ensure all C# delegates holding Lua functions are cleared
                if (GameApp.Instance != null && GameApp.Instance.NetManager != null)
                {
                    GameApp.Instance.NetManager.CleanupCallbacks();
                }

                try 
                {
                    LuaEnv.Dispose();
                }
                catch (System.Exception e)
                {
                    Debug.LogWarning("[XLuaManager] Dispose Warning: " + e.Message);
                }
                finally
                {
                    LuaEnv = null;
                }
            }
        }
    }
}