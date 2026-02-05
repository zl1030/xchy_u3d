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
            Debug.Log("[HotFix] Checking Version...");
            
            // 1. Get Remote Version
            using (UnityWebRequest uwr = UnityWebRequest.Get(_versionUrl))
            {
                yield return uwr.SendWebRequest();
                if (uwr.result != UnityWebRequest.Result.Success)
                {
                    OnError?.Invoke("Check Version Failed: " + uwr.error);
                    yield break;
                }
                string remoteVer = uwr.downloadHandler.text;
                Debug.Log($"[HotFix] Remote Version: {remoteVer}");
                // TODO: Compare with local version
            }

            // 2. Get File List
            Debug.Log("[HotFix] Downloading File List...");
            using (UnityWebRequest uwr = UnityWebRequest.Get(_fileListUrl))
            {
                yield return uwr.SendWebRequest();
                if (uwr.result != UnityWebRequest.Result.Success)
                {
                    // If filelist missing, maybe version match or error, skip for demo
                    Debug.LogWarning("[HotFix] FileList not found, skipping.");
                }
                else
                {
                    // TODO: Parse Json and compare file hash
                    string json = uwr.downloadHandler.text;
                    Debug.Log($"[HotFix] File List: {json}");
                }
            }

            // 3. Download Files (Mock)
            Debug.Log("[HotFix] Downloading Assets...");
            for (float i = 0; i <= 1.0f; i += 0.1f)
            {
                OnProgress?.Invoke(i);
                yield return new WaitForSeconds(0.1f);
            }

            OnComplete?.Invoke();
        }
    }
}
