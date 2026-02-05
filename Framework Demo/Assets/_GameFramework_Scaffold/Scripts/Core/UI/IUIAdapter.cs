using System;

namespace GameFramework
{
    public interface IUIAdapter
    {
        /// <summary>
        /// 初始化 UI 系统 (如创建 Canvas 或 GRoot)
        /// </summary>
        void Initialize();

        /// <summary>
        /// 打开窗口
        /// </summary>
        /// <param name="windowName">窗口名称</param>
        /// <param name="userData">用户数据</param>
        void OpenWindow(string windowName, object userData = null);

        /// <summary>
        /// 关闭窗口
        /// </summary>
        /// <param name="windowName">窗口名称</param>
        void CloseWindow(string windowName);

        /// <summary>
        /// 加载 UI 包 (主要用于 FairyGUI)
        /// </summary>
        /// <param name="packageName">包名</param>
        void LoadPackage(string packageName);
    }
}