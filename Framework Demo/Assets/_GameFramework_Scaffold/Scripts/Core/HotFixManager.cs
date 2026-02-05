using UnityEngine;
using UnityEngine.Networking;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using XLua;

namespace GameFramework
{
    [LuaCallCSharp]
    public class HotFixManager : MonoBehaviour
    {
        public Action<float> OnProgress;
        public Action OnComplete;
        public Action<string> OnError;

        private string _versionUrl;
        private string _fileListUrl;
        private string _savePath;

        public void StartHotFix(string resServerUrl)
        {
            _versionUrl = resServerUrl + "/version.txt";
            _fileListUrl = resServerUrl + "/filelist.json";
            _savePath = Application.persistentDataPath;

            StartCoroutine(CheckRoutine());
        }

        private IEnumerator CheckRoutine()
        {
            Debug.Log("[HotFix] 正在检查版本...");
            
            // 1. 获取远程版本
            using (UnityWebRequest uwr = UnityWebRequest.Get(_versionUrl))
            {
                yield return uwr.SendWebRequest();
                if (uwr.result != UnityWebRequest.Result.Success)
                {
                    OnError?.Invoke("检查版本失败: " + uwr.error);
                    yield break;
                }
                string remoteVer = uwr.downloadHandler.text;
                Debug.Log($"[HotFix] 远程版本: {remoteVer}");
                // TODO: 对比本地版本
            }

            // 2. 获取文件列表
            Debug.Log("[HotFix] 正在下载文件列表...");
            using (UnityWebRequest uwr = UnityWebRequest.Get(_fileListUrl))
            {
                yield return uwr.SendWebRequest();
                if (uwr.result != UnityWebRequest.Result.Success)
                {
                    // 如果 filelist 丢失，可能是版本匹配或错误，Demo 中跳过
                    Debug.LogWarning("[HotFix] 未找到文件列表，跳过。");
                }
                else
                {
                    // TODO: 解析 Json 并对比文件哈希
                    string json = uwr.downloadHandler.text;
                    Debug.Log($"[HotFix] 文件列表: {json}");
                }
            }

            // 3. 下载文件 (模拟)
            Debug.Log("[HotFix] 正在下载资源...");
            for (float i = 0; i <= 1.0f; i += 0.1f)
            {
                OnProgress?.Invoke(i);
                yield return new WaitForSeconds(0.1f);
            }

            OnComplete?.Invoke();
        }
    }
}