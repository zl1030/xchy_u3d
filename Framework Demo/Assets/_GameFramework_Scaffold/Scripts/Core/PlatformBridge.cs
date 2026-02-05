using UnityEngine;
using System.Runtime.InteropServices;

namespace GameFramework
{
    public interface IPlatformBridge
    {
        void CopyToClipboard(string text);
        string GetDeviceID();
    }

    public class PlatformBridge
    {
        private static IPlatformBridge _impl;

        public static void Initialize()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            _impl = new WebGLBridge();
#elif (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
            _impl = new MobileBridge();
#else
            _impl = new EditorBridge();
#endif
            Debug.Log($"[PlatformBridge] 已使用 {_impl.GetType().Name} 初始化");
        }

        public static void CopyToClipboard(string text)
        {
            _impl?.CopyToClipboard(text);
        }

        public static string GetDeviceID()
        {
            return _impl?.GetDeviceID() ?? "unknown_device";
        }
    }

    // ---------------- 实现 ----------------

    public class EditorBridge : IPlatformBridge
    {
        public void CopyToClipboard(string text)
        {
            GUIUtility.systemCopyBuffer = text;
            Debug.Log($"[EditorBridge] 已复制到剪贴板: {text}");
        }

        public string GetDeviceID()
        {
            return SystemInfo.deviceUniqueIdentifier;
        }
    }

    public class WebGLBridge : IPlatformBridge
    {
        [DllImport("__Internal")]
        private static extern void JS_CopyToClipboard(string text);

        [DllImport("__Internal")]
        private static extern string JS_GetDeviceID();

        public void CopyToClipboard(string text)
        {
            try { JS_CopyToClipboard(text); }
            catch { Debug.LogWarning("未找到 JS_CopyToClipboard"); }
        }

        public string GetDeviceID()
        {
            try { return JS_GetDeviceID(); }
            catch { return "webgl_device_id"; }
        }
    }

    public class MobileBridge : IPlatformBridge
    {
        public void CopyToClipboard(string text)
        {
            // Android/iOS 原生调用的实现
            GUIUtility.systemCopyBuffer = text;
        }

        public string GetDeviceID()
        {
            return SystemInfo.deviceUniqueIdentifier;
        }
    }
}