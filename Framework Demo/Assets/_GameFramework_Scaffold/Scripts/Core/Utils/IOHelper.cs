using UnityEngine;
using UnityEngine.Networking;
using System.IO;
using System.Threading.Tasks;

namespace GameFramework
{
    public static class IOHelper
    {
        /// <summary>
        /// 获取平台相关的 StreamingAssets 路径前缀
        /// </summary>
        public static string GetStreamingAssetsPath(string path)
        {
            string finalPath = Path.Combine(Application.streamingAssetsPath, path);
#if UNITY_EDITOR || UNITY_STANDALONE
            return "file://" + finalPath;
#elif UNITY_ANDROID
            return finalPath; // Android 下 UnityWebRequest 会自动处理 jar:file://
#elif UNITY_IOS
            return "file://" + finalPath;
#elif UNITY_WEBGL
            return finalPath; // WebGL 直接使用相对路径或绝对 URL
#else
            return "file://" + finalPath;
#endif
        }

        /// <summary>
        /// 异步读取文件 (跨平台，支持 WebGL/Android StreamingAssets)
        /// </summary>
        public static async Task<byte[]> ReadFileAsync(string path)
        {
            string url = path;
            if (!path.Contains("://") && !path.Contains("jar:"))
            {
                // 如果是相对路径，默认认为是 StreamingAssets
                // 注意：实际项目中可能需要区分 PersistentDataPath
                url = GetStreamingAssetsPath(path);
            }

            using (UnityWebRequest uwr = UnityWebRequest.Get(url))
            {
                var operation = uwr.SendWebRequest();
                while (!operation.isDone) await Task.Yield();

                if (uwr.result != UnityWebRequest.Result.Success)
                {
                    Debug.LogError($"[IOHelper] Read Error: {uwr.error}, URL: {url}");
                    return null;
                }

                return uwr.downloadHandler.data;
            }
        }

        /// <summary>
        /// 写入文件 (WebGL 下写入 PersistentDataPath 可能不可见或受限)
        /// </summary>
        public static void WriteFile(string path, byte[] data)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            // WebGL 写入建议使用 PlayerPrefs 或 IndexedDB 插件
            // 这里简单演示写入 PersistentDataPath (Unity WebGL 2.0 支持映射到 IDB)
            string fullPath = Path.Combine(Application.persistentDataPath, path);
            // 确保目录存在
            string dir = Path.GetDirectoryName(fullPath);
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            File.WriteAllBytes(fullPath, data);
#else
            string fullPath = Path.Combine(Application.persistentDataPath, path);
            string dir = Path.GetDirectoryName(fullPath);
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            File.WriteAllBytes(fullPath, data);
#endif
        }
    }
}