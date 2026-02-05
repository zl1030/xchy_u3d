-- Demo main.lua

local GameNet = require "GameNet"

-- 简单的全局状态
local AppState = {
    isLoggedIn = false,
    serverName = "",
}

local function Init()
    print("[Lua] Main Start")
    
    -- 初始化网络
    GameNet:Init()

    -- 注册回调
    GameNet:RegisterCallback("LoginRes", function(msgObj)
        print("[Lua] Login Success! RetCode: " .. tostring(msgObj.RetCode))
        AppState.isLoggedIn = true
        CS.GameFramework.Demo.UIDemoFactory.CloseLoginWindow()
        CS.GameFramework.Demo.UIDemoFactory.CreateServerWindow(function(serverName)
            OnSelectServer(serverName)
        end)
    end)

    -- 显示登录UI
    CS.GameFramework.Demo.UIDemoFactory.CreateLoginWindow(function(acc, pwd)
        OnLogin(acc, pwd)
    end)
end

function OnLogin(acc, pwd)
    print("[Lua] Request Login: " .. acc)
    
    -- 模拟发送 HTTP 登录请求 (这里直接跳过 HTTP，假设拿到 Token)
    -- 实际应调用 HttpManager
    
    -- 建立 WebSocket 连接
    GameNet:Connect("ws://127.0.0.1:8888")
    
    -- 注册连接成功回调
    GameNet.onConnectCallback = function()
        print("[Lua] WS Connected, Sending LoginReq...")
        
        -- 发送 Protobuf (使用 C# 对象)
        GameNet:Send("LoginReq", function(req)
            req.Account = acc
            req.Password = pwd
        end)
    end
end

function OnSelectServer(serverName)
    print("[Lua] Enter Game: " .. serverName)
    AppState.serverName = serverName
    CS.GameFramework.Demo.UIDemoFactory.CloseServerWindow()
    
    -- 进入游戏场景
    EnterGameScene()
end

function EnterGameScene()
    print("[Lua] Creating 3D Character...")
    
    -- 创建一个胶囊体作为主角
    local go = CS.UnityEngine.GameObject.CreatePrimitive(CS.UnityEngine.PrimitiveType.Capsule)
    go.name = "PlayerDummy"
    go.transform.position = CS.UnityEngine.Vector3(0, 1, 0)
    
    -- 挂载动画脚本
    go:AddComponent(typeof(CS.GameFramework.Demo.SimpleAnim))
    
    -- 设置相机
    local cam = CS.UnityEngine.Camera.main
    if cam then
        cam.transform.position = CS.UnityEngine.Vector3(0, 3, -5)
        cam.transform:LookAt(go.transform)
    end
end

-- 启动
Init()