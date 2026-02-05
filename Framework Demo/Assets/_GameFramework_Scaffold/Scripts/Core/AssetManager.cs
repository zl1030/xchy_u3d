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
        
        // WebGL: 远程 URL; Editor/Mobile: 本地路径或远程 URL，取决于模式
        public string RemoteUrlBase = "http://localhost:8080/bundles/";

        public async Task<T> LoadAssetAsync<T>(string bundleName, string assetName) where T : UnityEngine.Object
        {
#if UNITY_EDITOR
            // 编辑器下模拟加载：直接查找 AssetDatabase
            string[] guids = UnityEditor.AssetDatabase.FindAssets(assetName + " t:" + typeof(T).Name);
            if (guids.Length > 0)
            {
                // 默认取第一个匹配的
                string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guids[0]);
                Debug.Log($"[AssetManager] Editor Sim Load: {path}");
                // 模拟异步延迟
                await Task.Yield(); 
                return UnityEditor.AssetDatabase.LoadAssetAtPath<T>(path);
            }
            else
            {
                Debug.LogWarning($"[AssetManager] Editor Sim: Could not find asset \u0027{assetName}\u0027 in project.");
            }
#endif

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
            Debug.Log($"[AssetManager] 正在加载 Bundle: {url}");

            using (UnityWebRequest uwr = UnityWebRequestAssetBundle.GetAssetBundle(url))
            {
                var operation = uwr.SendWebRequest();
                while (!operation.isDone) await Task.Yield();

                if (uwr.result != UnityWebRequest.Result.Success)
                {
                    // 在编辑器下，如果模拟加载失败了，也不必报错，因为可能只是没打 Bundle
#if !UNITY_EDITOR
                    Debug.LogError($"[AssetManager] 加载错误: {uwr.error} URL: {url}");
#else
                    Debug.LogWarning($"[AssetManager] Bundle Load Failed (Expected in Editor if not built): {url}");
#endif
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
            // 编辑器模拟模式：从 StreamingAssets 或本地文件加载
            return "file://" + Application.streamingAssetsPath + "/" + bundleName;
#elif UNITY_WEBGL
            // WebGL 模式：从远程服务器加载
            return RemoteUrlBase + bundleName;
#else
            // 移动端模式：检查 PersistentDataPath (热更新) -> StreamingAssets
            string localPath = Application.persistentDataPath + "/" + bundleName;
            if (System.IO.File.Exists(localPath)) return "file://" + localPath;
            return Application.streamingAssetsPath + "/" + bundleName;
#endif
        }
    }
}