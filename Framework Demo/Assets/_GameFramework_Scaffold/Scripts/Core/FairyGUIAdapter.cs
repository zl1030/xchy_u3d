using UnityEngine;
// using FairyGUI; // 注释掉直到安装了 FairyGUI 包

namespace GameFramework
{
    // 用于在没有 FairyGUI 时编译的模拟类
    public class FairyGUIAdapter : IUIAdapter //, UIPackage.IObjectFactory
    {
        public void Initialize()
        {
            // GRoot.inst.SetContentScaleFactor(1920, 1080);
            // UIPackage.customLoader = LoadPackageAsync;
            Debug.Log("[FairyGUIAdapter] 已初始化 (模拟)");
        }

        public void OpenWindow(string windowName, object userData = null)
        {
            // var win = UIPackage.CreateObject("PackageName", windowName).asWindow;
            // win.Show();
            Debug.Log($"[FairyGUIAdapter] 模拟打开窗口: {windowName}");
        }

        public void CloseWindow(string windowName)
        {
            // Close logic
            Debug.Log($"[FairyGUIAdapter] 模拟关闭窗口: {windowName}");
        }

        public void LoadPackage(string packageName)
        {
            // UIPackage.AddPackage(packageName);
            Debug.Log($"[FairyGUIAdapter] 模拟加载包: {packageName}");
        }

        // 异步加载器的实现将在这里
        // 匹配新的 AssetManager 接口
    }
}