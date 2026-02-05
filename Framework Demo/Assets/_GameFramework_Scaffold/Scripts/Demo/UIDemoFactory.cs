using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System.Collections.Generic;
using XLua;

namespace GameFramework.Demo
{
    [LuaCallCSharp]
    public class UIDemoFactory : MonoBehaviour
    {
        private static Canvas _canvas;
        private static Dictionary<string, GameObject> _windows = new Dictionary<string, GameObject>();

        private static void EnsureCanvas()
        {
            if (_canvas != null) return;

            // Create EventSystem if missing
            if (UnityEngine.EventSystems.EventSystem.current == null)
            {
                GameObject eventSystem = new GameObject("EventSystem");
                eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
                eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
                DontDestroyOnLoad(eventSystem);
            }

            GameObject go = new GameObject("DemoCanvas");
            _canvas = go.AddComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            go.AddComponent<CanvasScaler>();
            go.AddComponent<GraphicRaycaster>();
            DontDestroyOnLoad(go);
        }

        public static void CreateLoginWindow(UnityAction<string, string> onLoginClick)
        {
            EnsureCanvas();
            if (_windows.ContainsKey("Login")) return;

            // Panel
            GameObject panel = CreatePanel("LoginWindow", new Color(0.2f, 0.2f, 0.2f, 0.9f));
            _windows["Login"] = panel;

            // Title
            CreateText(panel, "Title", "GAME LOGIN", new Vector2(0, 150), 40, Color.white);

            // Inputs
            var inputAcc = CreateInputField(panel, "InputAcc", "Account...", new Vector2(0, 50));
            var inputPwd = CreateInputField(panel, "InputPwd", "Password...", new Vector2(0, -20));

            // Button
            CreateButton(panel, "BtnLogin", "LOGIN", new Vector2(0, -100), () => {
                onLoginClick?.Invoke(inputAcc.text, inputPwd.text);
            });
        }

        public static void CloseLoginWindow()
        {
            if (_windows.TryGetValue("Login", out GameObject go))
            {
                Destroy(go);
                _windows.Remove("Login");
            }
        }

        public static void CreateServerWindow(UnityAction<string> onEnterGame)
        {
            EnsureCanvas();
            if (_windows.ContainsKey("Server")) return;

            GameObject panel = CreatePanel("ServerWindow", new Color(0.1f, 0.1f, 0.3f, 0.9f));
            _windows["Server"] = panel;

            CreateText(panel, "Title", "SELECT SERVER", new Vector2(0, 150), 36, Color.yellow);

            // Server List (Mock)
            string[] servers = { "Server 1 (Hot)", "Server 2 (New)", "Server 3" };
            for (int i = 0; i < servers.Length; i++)
            {
                string sName = servers[i];
                CreateButton(panel, "BtnServer" + i, sName, new Vector2(0, 50 - i * 60), () => {
                    onEnterGame?.Invoke(sName);
                });
            }
        }

        public static void CloseServerWindow()
        {
            if (_windows.TryGetValue("Server", out GameObject go))
            {
                Destroy(go);
                _windows.Remove("Server");
            }
        }

        // --- Helpers ---

        private static GameObject CreatePanel(string name, Color color)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(_canvas.transform, false);
            Image img = go.AddComponent<Image>();
            img.color = color;
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            return go;
        }

        private static InputField CreateInputField(GameObject parent, string name, string placeholder, Vector2 pos)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            
            Image bg = go.AddComponent<Image>();
            bg.color = Color.white;
            
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(300, 40);
            rt.anchoredPosition = pos;

            GameObject textGo = new GameObject("Text");
            textGo.transform.SetParent(go.transform, false);
            Text text = textGo.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.color = Color.black;
            text.alignment = TextAnchor.MiddleLeft;
            text.rectTransform.anchorMin = Vector2.zero;
            text.rectTransform.anchorMax = Vector2.one;
            text.rectTransform.offsetMin = new Vector2(10, 0);
            text.rectTransform.offsetMax = new Vector2(-10, 0);

            InputField input = go.AddComponent<InputField>();
            input.textComponent = text;
            
            // Placeholder
            GameObject phGo = new GameObject("Placeholder");
            phGo.transform.SetParent(go.transform, false);
            Text ph = phGo.AddComponent<Text>();
            ph.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            ph.text = placeholder;
            ph.color = Color.gray;
            ph.fontStyle = FontStyle.Italic;
            ph.alignment = TextAnchor.MiddleLeft;
            ph.rectTransform.anchorMin = Vector2.zero;
            ph.rectTransform.anchorMax = Vector2.one;
            ph.rectTransform.offsetMin = new Vector2(10, 0);
            ph.rectTransform.offsetMax = new Vector2(-10, 0);
            input.placeholder = ph;

            return input;
        }

        private static void CreateButton(GameObject parent, string name, string txt, Vector2 pos, UnityAction onClick)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            
            Image bg = go.AddComponent<Image>();
            bg.color = new Color(0.8f, 0.8f, 0.8f);

            RectTransform rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(200, 50);
            rt.anchoredPosition = pos;

            Button btn = go.AddComponent<Button>();
            btn.onClick.AddListener(onClick);

            CreateText(go, "BtnText", txt, Vector2.zero, 24, Color.black);
        }

        private static void CreateText(GameObject parent, string name, string content, Vector2 pos, int fontSize, Color color)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            Text text = go.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.text = content;
            text.fontSize = fontSize;
            text.color = color;
            text.alignment = TextAnchor.MiddleCenter;
            text.rectTransform.anchoredPosition = pos;
            text.rectTransform.sizeDelta = new Vector2(400, 100);
        }
    }
}