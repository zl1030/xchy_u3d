-- UI 视图基类
local View = Class("View")

function View:ctor(ctrl, windowName)
    self.ctrl = ctrl
    self.windowName = windowName
    self.gameObject = nil
    self.transform = nil
end

function View:Open(userData)
    local CS_UIManager = CS.GameFramework.GameApp.Instance.UIManager
    CS_UIManager:OpenWindow(self.windowName, userData)
    -- 注意：这里只是通知 C# 打开窗口
    -- 真正的 View 初始化应该在 C# 加载完 Prefab 后回调
    -- 在本 Demo 简化版中，我们假设 Controller 会处理业务，View 暂时只作为逻辑概念
    -- 实际项目中，C# 侧应该有一个 LuaBehaviour 绑定到 Prefab 上，并回调 Lua 的 OnInit/OnOpen
end

function View:Close()
    local CS_UIManager = CS.GameFramework.GameApp.Instance.UIManager
    CS_UIManager:CloseWindow(self.windowName)
end

function View:OnOpen(userData)
    -- 子类重写：窗口打开时调用
end

function View:OnClose()
    -- 子类重写：窗口关闭时调用
end

return View