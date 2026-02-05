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

            Debug.Log("[XLuaManager] LuaEnv 已初始化。");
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
            // 1. 编辑器模式：直接从文件系统加载（支持 .lua 后缀）
            string[] searchPaths = new string[] {
                Application.dataPath + "/_GameFramework_Scaffold/Resources/Lua/", // 优先级 1
                Application.dataPath + "/Resources/Lua/" // 优先级 2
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
            // 2. 运行时模式 (WebGL/Mobile)：从 AssetBundle 加载 (通过 AssetManager)
            // 注意：在第三阶段 AssetManager 实现中，我们需要确保它可以从 AB 加载 Lua。
            // 目前，如果我们没有构建 AB，这将失败。
            // 但既然我们目标是 "方案 B" (AB)，这是正确的路径。
            
            // 临时回退：用于没有 AB 的简单测试 (如果 Resources 有 .txt 文件)
            string resPath = "Lua/" + filepath;
            TextAsset file = Resources.Load<TextAsset>(resPath);
            if (file != null) return file.bytes;
#endif

            // TODO: 调用 AssetManager 从 AB 加载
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
                // 确保清除所有持有 Lua 函数的 C# 委托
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
                    Debug.LogWarning("[XLuaManager] Dispose 警告: " + e.Message);
                }
                finally
                {
                    LuaEnv = null;
                }
            }
        }
    }
}