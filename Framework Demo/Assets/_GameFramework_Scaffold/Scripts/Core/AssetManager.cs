using UnityEngine;
using UnityEngine.Networking;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using XLua;

namespace GameFramework
{
    [LuaCallCSharp]
    public class AssetManager : MonoBehaviour
    {
        public static AssetManager Instance => GameApp.Instance.ResManager;

        private Dictionary<string, AssetBundle> _loadedBundles = new Dictionary<string, AssetBundle>();
        
        // WebGL: Remote URL; Editor/Mobile: Local Path or Remote URL depending on mode
        public string RemoteUrlBase = "http://localhost:8080/bundles/";

        public async Task<T> LoadAssetAsync<T>(string bundleName, string assetName) where T : UnityEngine.Object
        {
            AssetBundle bundle = await LoadBundleAsync(bundleName);
            if (bundle == null) return null;

            AssetBundleRequest request = bundle.LoadAssetAsync<T>(assetName);
            while (!request.isDone) await Task.Yield();

            return request.asset as T;
        }

        public async Task<AssetBundle> LoadBundleAsync(string bundleName)
        {
            if (_loadedBundles.ContainsKey(bundleName))
            {
                return _loadedBundles[bundleName];
            }

            string url = GetBundleUrl(bundleName);
            Debug.Log($"[AssetManager] Loading Bundle: {url}");

            using (UnityWebRequest uwr = UnityWebRequestAssetBundle.GetAssetBundle(url))
            {
                var operation = uwr.SendWebRequest();
                while (!operation.isDone) await Task.Yield();

                if (uwr.result != UnityWebRequest.Result.Success)
                {
                    Debug.LogError($"[AssetManager] Load Error: {uwr.error} URL: {url}");
                    return null;
                }

                AssetBundle bundle = DownloadHandlerAssetBundle.GetContent(uwr);
                if (bundle != null)
                {
                    _loadedBundles[bundleName] = bundle;
                }
                return bundle;
            }
        }

        public void UnloadBundle(string bundleName, bool unloadAllLoadedObjects)
        {
            if (_loadedBundles.TryGetValue(bundleName, out AssetBundle bundle))
            {
                bundle.Unload(unloadAllLoadedObjects);
                _loadedBundles.Remove(bundleName);
            }
        }

        private string GetBundleUrl(string bundleName)
        {
#if UNITY_EDITOR
            // Editor Simulate Mode: Load from StreamingAssets or Local File
            return "file://" + Application.streamingAssetsPath + "/" + bundleName;
#elif UNITY_WEBGL
            // WebGL Mode: Load from Remote Server
            return RemoteUrlBase + bundleName;
#else
            // Mobile Mode: Check PersistentDataPath (Hotfix) -> StreamingAssets
            string localPath = Application.persistentDataPath + "/" + bundleName;
            if (System.IO.File.Exists(localPath)) return "file://" + localPath;
            return Application.streamingAssetsPath + "/" + bundleName;
#endif
        }
    }
}
