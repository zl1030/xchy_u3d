-- Framework Demo Entry
local Main = {}

-- 初始化全局变量
_G.Class = require("Framework.Class")

function Main.Init()
    print("[Lua] Main Start")
    
    -- 加载 Demo 业务
    -- 实际项目中，这里应该根据流程状态机来加载
    -- 比如通过 ProcedureLaunch 传递参数，决定进入哪个业务
    
    local LoginCtrl = require("Game.Demo.LoginCtrl").New()
    LoginCtrl:Start()
end

-- 启动
Main.Init()