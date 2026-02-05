-- 登录业务控制器
local LoginCtrl = Class("LoginCtrl")

local Network = require("Framework.NetworkCtrl").New() -- 实例化网络控制器
local UIMgr = require("Framework.UIManager").New()     -- 实例化UI管理器
local LoginView = require("Game.Demo.LoginView")       -- 引入 View

local CS_DemoFactory = CS.GameFramework.Demo.UIDemoFactory

function LoginCtrl:ctor()
    self:InitNetEvents()
    self.view = LoginView.New(self)
end

function LoginCtrl:InitNetEvents()
    -- 注册登录回包
    Network:Register(1002, function(msg) self:OnLoginRes(msg) end)
end

function LoginCtrl:Start()
    print("[Lua] LoginCtrl Start")
    
    -- 连接服务器 (这里硬编码地址，实际应读配置)
    Network:Connect("ws://127.0.0.1:8080")
    
    -- 打开登录界面 (View 负责显示)
    self.view:Open()
end

function LoginCtrl:OnLoginClick(acc, pwd)
    print("[Lua] Request Login: " .. acc)
    
    -- 构造 Protobuf 消息 (C# 对象)
    local req = CS.GameFramework.Proto.LoginReq()
    req.Account = acc
    req.Password = pwd
    
    -- 发送请求
    Network:Send(1001, req)
end

function LoginCtrl:OnLoginRes(msg)
    print("[Lua] Login Response: " .. tostring(msg.RetCode))
    
    if msg.RetCode == 0 then
        -- 登录成功，关闭登录界面
        self.view:Close()
        
        -- 打开选服界面 (这里暂不抽象 View，仅演示 LoginView)
        CS_DemoFactory.CreateServerWindow(function(serverName)
            self:OnServerSelect(serverName)
        end)
    else
        print("[Lua] Login Failed!")
    end
end

function LoginCtrl:OnServerSelect(serverName)
    print("[Lua] Select Server: " .. serverName)
    
    -- 关闭选服界面
    CS_DemoFactory.CloseServerWindow()
    
    -- 进入游戏场景 (这里调用 C# 的 FSM 切换场景)
    -- 通过 Blackboard 传递参数
    local fsm = CS.GameFramework.GameApp.Instance.ProcedureManager.Fsm
    fsm:SetData("NextScene", "GameScene") -- 假设有一个 GameScene
    
    -- 切换状态
    local changeSceneState = CS.GameFramework.ProcedureChangeScene
    fsm:ChangeState(typeof(changeSceneState))
end

return LoginCtrl