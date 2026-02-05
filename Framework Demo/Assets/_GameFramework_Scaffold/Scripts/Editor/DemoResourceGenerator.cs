using UnityEngine;
using UnityEditor;
using System.IO;

public class DemoResourceGenerator
{
    [InitializeOnLoadMethod]
    private static void CheckAndCreateResources()
    {
        // 确保 Resources/UI 目录存在
        string uiPath = "Assets/Resources/UI";
        if (!Directory.Exists(uiPath))
        {
            Directory.CreateDirectory(uiPath);
        }

        // 检查 LoginWindow.prefab
        string loginWindowPath = uiPath + "/LoginWindow.prefab";
        if (!File.Exists(loginWindowPath))
        {
            CreateLoginWindow(loginWindowPath);
        }
        
        // 检查 LoadingWindow.prefab (之前代码有引用)
        string loadingWindowPath = uiPath + "/LoadingWindow.prefab";
        if (!File.Exists(loadingWindowPath))
        {
            CreateLoadingWindow(loadingWindowPath);
        }
    }

    private static void CreateLoginWindow(string path)
    {
        GameObject go = new GameObject("LoginWindow");
        
        // 添加 CanvasScaler 等基础组件 (虽然 UGUIAdapter 的 Root 已经有了，但窗口本身通常是 Panel)
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        // 背景
        GameObject bg = new GameObject("Background");
        bg.transform.SetParent(go.transform, false);
        var bgImage = bg.AddComponent<UnityEngine.UI.Image>();
        bgImage.color = new Color(0.2f, 0.2f, 0.4f, 1f);
        RectTransform bgRt = bg.GetComponent<RectTransform>();
        bgRt.anchorMin = Vector2.zero;
        bgRt.anchorMax = Vector2.one;
        bgRt.offsetMin = Vector2.zero;
        bgRt.offsetMax = Vector2.zero;

        // 标题
        GameObject title = new GameObject("Title");
        title.transform.SetParent(go.transform, false);
        var text = title.AddComponent<UnityEngine.UI.Text>();
        text.text = "Framework Demo Login";
        // Unity 2022+ 移除了 Arial.ttf，改用 LegacyRuntime.ttf
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (text.font == null) text.font = Resources.GetBuiltinResource<Font>("Arial.ttf"); // 兼容旧版

        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.fontSize = 40;
        RectTransform titleRt = title.GetComponent<RectTransform>();
        titleRt.anchoredPosition = new Vector2(0, 100);
        titleRt.sizeDelta = new Vector2(400, 100);

        // 模拟按钮 (实际交互需要绑定脚本，这里仅作视觉展示)
        GameObject btn = new GameObject("LoginButton");
        btn.transform.SetParent(go.transform, false);
        var img = btn.AddComponent<UnityEngine.UI.Image>();
        img.color = Color.green;
        var button = btn.AddComponent<UnityEngine.UI.Button>();
        RectTransform btnRt = btn.GetComponent<RectTransform>();
        btnRt.anchoredPosition = new Vector2(0, -50);
        btnRt.sizeDelta = new Vector2(200, 60);

        GameObject btnTextGo = new GameObject("Text");
        btnTextGo.transform.SetParent(btn.transform, false);
        var btnText = btnTextGo.AddComponent<UnityEngine.UI.Text>();
        btnText.text = "Click to Login (Mock)";
        
        btnText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (btnText.font == null) btnText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");

        btnText.alignment = TextAnchor.MiddleCenter;
        btnText.color = Color.black;
        RectTransform btnTextRt = btnTextGo.GetComponent<RectTransform>();
        btnTextRt.anchorMin = Vector2.zero;
        btnTextRt.anchorMax = Vector2.one;
        btnTextRt.offsetMin = Vector2.zero;
        btnTextRt.offsetMax = Vector2.zero;
        
        // 保存为 Prefab
        PrefabUtility.SaveAsPrefabAsset(go, path);
        GameObject.DestroyImmediate(go);
        
        Debug.Log("[DemoResourceGenerator] Created LoginWindow Prefab at " + path);
    }

    private static void CreateLoadingWindow(string path)
    {
        GameObject go = new GameObject("LoadingWindow");
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        GameObject bg = new GameObject("Background");
        bg.transform.SetParent(go.transform, false);
        var bgImage = bg.AddComponent<UnityEngine.UI.Image>();
        bgImage.color = new Color(0, 0, 0, 0.8f);
        RectTransform bgRt = bg.GetComponent<RectTransform>();
        bgRt.anchorMin = Vector2.zero;
        bgRt.anchorMax = Vector2.one;
        bgRt.offsetMin = Vector2.zero;
        bgRt.offsetMax = Vector2.zero;

        GameObject textGo = new GameObject("Text");
        textGo.transform.SetParent(go.transform, false);
        var text = textGo.AddComponent<UnityEngine.UI.Text>();
        text.text = "Loading...";
        
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (text.font == null) text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");

        text.color = Color.white;
        text.fontSize = 30;
        text.alignment = TextAnchor.MiddleCenter;

        PrefabUtility.SaveAsPrefabAsset(go, path);
        GameObject.DestroyImmediate(go);
        
        Debug.Log("[DemoResourceGenerator] Created LoadingWindow Prefab at " + path);
    }
}