using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

namespace GameFramework
{
    public class UGUIAdapter : IUIAdapter
    {
        private Canvas _rootCanvas;
        private Transform _windowRoot;
        private Dictionary<string, GameObject> _windows = new Dictionary<string, GameObject>();

        public void Initialize()
        {
            // 查找场景中是否已经存在 UGUI_Root (防止重复创建)
            GameObject go = GameObject.Find("UGUI_Root");
            if (go == null)
            {
                go = new GameObject("UGUI_Root");
                GameObject.DontDestroyOnLoad(go);
                go.layer = 5; // Set to UI Layer

                // 1. 创建 UI Camera
                GameObject camGo = new GameObject("UICamera");
                camGo.layer = 5; // Set to UI Layer
                camGo.transform.SetParent(go.transform, false);
                Camera uiCamera = camGo.AddComponent<Camera>();
                // 如果场景中没有其他相机，UI相机负责清除背景；如果有，通常 UI 相机是 Depth only
                // 这里作为 Demo，我们假设它是主相机之一，使用 SolidColor 清除
                uiCamera.clearFlags = CameraClearFlags.SolidColor; 
                uiCamera.backgroundColor = new Color(0.1f, 0.1f, 0.1f, 1f); // 深灰色背景
                uiCamera.cullingMask = 1 << 5; // Layer 5 is UI
                uiCamera.orthographic = true;
                uiCamera.orthographicSize = 5;
                uiCamera.depth = 100; // 保证 UI 在最上层

                // 2. 创建 Canvas
                _rootCanvas = go.AddComponent<Canvas>();
                _rootCanvas.renderMode = RenderMode.ScreenSpaceCamera;
                _rootCanvas.worldCamera = uiCamera;
                _rootCanvas.planeDistance = 100;

                CanvasScaler scaler = go.AddComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920, 1080);

                go.AddComponent<GraphicRaycaster>();

                // 确保 EventSystem 存在
                if (UnityEngine.EventSystems.EventSystem.current == null)
                {
                    GameObject eventSystem = new GameObject("EventSystem");
                    eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
                    eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
                    GameObject.DontDestroyOnLoad(eventSystem);
                }
            }
            else
            {
                _rootCanvas = go.GetComponent<Canvas>();
            }

            _windowRoot = go.transform;
            Debug.Log("[UGUIAdapter] Initialized.");
        }

        public async void OpenWindow(string windowName, object userData = null)
        {
            if (_windows.ContainsKey(windowName))
            {
                // 如果已打开，提到最上层
                if (_windows[windowName] != null)
                {
                    _windows[windowName].transform.SetAsLastSibling();
                    return;
                }
                else
                {
                    _windows.Remove(windowName);
                }
            }

            // 从 AssetBundle 加载 UI Prefab
            // 假设 UI Prefab 都在 "ui/prefabs" 包中，且名字为 windowName
            // 这里为了演示，支持 Resources 兜底
            GameObject prefab = await AssetManager.Instance.LoadAssetAsync<GameObject>("ui/prefabs", windowName);
            
            if (prefab == null)
            {
                // 尝试从 Resources 加载 (兼容旧代码)
                prefab = Resources.Load<GameObject>($"UI/{windowName}");
            }

            if (prefab == null)
            {
                Debug.LogError($"[UGUIAdapter] Failed to load window: {windowName}");
                return;
            }

            GameObject window = GameObject.Instantiate(prefab, _windowRoot);
            window.name = windowName;
            
            // 递归设置 Layer 为 UI
            SetLayerRecursively(window, 5);
            
            // 确保窗口在实例化后重置位置和缩放
            RectTransform rt = window.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.anchoredPosition = Vector2.zero;
                rt.localScale = Vector3.one;
                // 强制占满全屏 (如果是全屏窗口)
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;
            }

            _windows[windowName] = window;

            Debug.Log($"[UGUIAdapter] Opened window: {windowName}");
        }

        public void CloseWindow(string windowName)
        {
            if (_windows.TryGetValue(windowName, out GameObject window))
            {
                if (window != null)
                {
                    GameObject.Destroy(window);
                }
                _windows.Remove(windowName);
                Debug.Log($"[UGUIAdapter] Closed window: {windowName}");
            }
        }

        public void LoadPackage(string packageName)
        {
            // UGUI 不需要预加载包，AssetManager 会自动处理依赖
        }

        private void SetLayerRecursively(GameObject obj, int newLayer)
        {
            if (obj == null) return;
            obj.layer = newLayer;
            foreach (Transform child in obj.transform)
            {
                if (child == null) continue;
                SetLayerRecursively(child.gameObject, newLayer);
            }
        }
    }
}