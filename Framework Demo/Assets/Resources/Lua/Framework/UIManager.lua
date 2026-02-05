-- UI 管理器 (单例)
local UIManager = Class("UIManager")

local CS_UIManager = CS.GameFramework.GameApp.Instance.UIManager

function UIManager:ctor()
    self.windows = {} -- name -> {view, ctrl} (如果需要 Ctrl)
end

function UIManager:OpenWindow(name, userData)
    -- 调用 C# 打开窗口 (加载资源)
    CS_UIManager:OpenWindow(name, userData)
    
    -- 在 C# 侧创建好 GameObject 后，通常会挂载一个 LuaBehaviour 来触发 Lua 侧的生命周期
    -- 但这里的 Demo 比较简单，我们直接在 C# 打开后，假设 View 脚本会自己初始化
    -- 为了更完善的 MVC，我们应该在这里 require 对应的 Lua 脚本并初始化
end

function UIManager:CloseWindow(name)
    CS_UIManager:CloseWindow(name)
end

return UIManager