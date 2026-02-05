using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.IO;

namespace GameFramework.Demo
{
    public class GameLauncher : MonoBehaviour
    {
        public string ResServerUrl = "http://127.0.0.1:8080";
        private bool _isInitialized = false;

        private void Start()
        {
            DontDestroyOnLoad(gameObject);
            StartCoroutine(LaunchRoutine());
        }

        private IEnumerator LaunchRoutine()
        {
            // 1. Ensure GameApp Created
            if (GameApp.Instance == null)
            {
                GameObject appGo = new GameObject("GameApp");
                appGo.AddComponent<GameApp>();
            }

            // Wait for GameApp init
            yield return null;
            yield return null;

            Debug.Log("[Launcher] Starting HotFix...");
            
            // 2. Start Hotfix
            bool hotfixDone = false;
            var hotfix = GameApp.Instance.gameObject.AddComponent<HotFixManager>();
            hotfix.OnComplete = () => hotfixDone = true;
            hotfix.OnError = (msg) => { Debug.LogError(msg); hotfixDone = true; };
            hotfix.StartHotFix(ResServerUrl);

            while (!hotfixDone) yield return null;

            Debug.Log("[Launcher] HotFix Complete. Starting Lua...");

            // 3. Start Lua
            GameApp.Instance.LuaManager.StartGame();
            _isInitialized = true;
        }

        private void OnGUI()
        {
            if (!_isInitialized)
            {
                GUI.Label(new Rect(10, 10, 200, 30), "Initializing...");
                return;
            }

            // Debug Panel
            if (GUI.Button(new Rect(10, 10, 150, 40), "Reload Lua"))
            {
                GameApp.Instance.LuaManager.Dispose();
                GameApp.Instance.LuaManager.Initialize();
                GameApp.Instance.LuaManager.StartGame();
            }
        }
    }
}
