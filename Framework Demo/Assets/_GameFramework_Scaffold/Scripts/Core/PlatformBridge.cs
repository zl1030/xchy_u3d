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
            Debug.Log($"[PlatformBridge] Initialized with {_impl.GetType().Name}");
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

    // ---------------- Implementations ----------------

    public class EditorBridge : IPlatformBridge
    {
        public void CopyToClipboard(string text)
        {
            GUIUtility.systemCopyBuffer = text;
            Debug.Log($"[EditorBridge] Copied to clipboard: {text}");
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
            catch { Debug.LogWarning("JS_CopyToClipboard not found"); }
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
            // Implementation for Android/iOS native calls
            GUIUtility.systemCopyBuffer = text;
        }

        public string GetDeviceID()
        {
            return SystemInfo.deviceUniqueIdentifier;
        }
    }
}
