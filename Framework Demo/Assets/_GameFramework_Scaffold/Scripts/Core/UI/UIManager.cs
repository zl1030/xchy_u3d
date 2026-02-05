using UnityEngine;
using XLua;

namespace GameFramework
{
    [LuaCallCSharp]
    public class UIManager : MonoBehaviour
    {
        private IUIAdapter _adapter;

        public void SetAdapter(IUIAdapter adapter)
        {
            _adapter = adapter;
            _adapter?.Initialize();
            Debug.Log($"[UIManager] Adapter set to {_adapter?.GetType().Name}");
        }

        public void OpenWindow(string windowName, object userData = null)
        {
            if (_adapter == null)
            {
                Debug.LogError("[UIManager] No adapter set!");
                return;
            }
            _adapter.OpenWindow(windowName, userData);
        }

        public void CloseWindow(string windowName)
        {
            _adapter?.CloseWindow(windowName);
        }

        public void LoadPackage(string packageName)
        {
            _adapter?.LoadPackage(packageName);
        }
    }
}