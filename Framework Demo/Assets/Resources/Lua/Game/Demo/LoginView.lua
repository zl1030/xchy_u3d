local View = require("Framework.View")
local LoginView = Class("LoginView", View)

local CS_DemoFactory = CS.GameFramework.Demo.UIDemoFactory

function LoginView:ctor(ctrl)
    -- 调用父类构造
    View.ctor(self, ctrl, "LoginWindow")
end

function LoginView:OnOpen(userData)
    -- 模拟：因为我们没有真正的 UI 框架，这里还是调用 Factory
    -- 但逻辑上，这里应该是绑定按钮事件
    CS_DemoFactory.CreateLoginWindow(function(acc, pwd)
        if self.ctrl then
            self.ctrl:OnLoginClick(acc, pwd)
        end
    end)
end

function LoginView:OnClose()
    CS_DemoFactory.CloseLoginWindow()
end

return LoginView