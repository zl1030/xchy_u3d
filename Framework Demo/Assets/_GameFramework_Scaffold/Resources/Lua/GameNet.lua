local GameNet = {}

-- 引入 C# 命名空间
local Proto = CS.GameFramework.Proto

-- 协议 ID 映射 (LoginReq=1001, LoginRes=1002)
-- 实际项目中这些映射应由工具自动生成
local ProtoID = {
    [1001] = "LoginReq",
    [1002] = "LoginRes",
}
local Name2ID = {
    LoginReq = 1001,
    LoginRes = 1002,
}

function GameNet:Init()
    print("[GameNet] Init...")
    self.callbacks = {}
    
    -- 获取 C# NetworkManager 实例
    local app = CS.GameFramework.GameApp.Instance
    self.netMgr = app.NetManager

    -- 绑定 C# 回调
    self.netMgr.OnConnect = function() self:OnConnect() end
    self.netMgr.OnClose = function() self:OnClose() end
    self.netMgr.OnError = function(msg) self:OnError(msg) end
    
    -- 注意：OnMessage 现在接收 (int id, object protoObj)
    self.netMgr.OnMessageObj = function(id, obj) self:OnMessage(id, obj) end
end

function GameNet:Connect(url)
    self.netMgr:Connect(url)
end

function GameNet:OnConnect()
    print("[GameNet] Lua OnConnect")
    if self.onConnectCallback then
        self.onConnectCallback()
    end
end

function GameNet:OnClose()
    print("[GameNet] Lua OnClose")
end

function GameNet:OnError(msg)
    print("[GameNet] Lua OnError: " .. msg)
end

function GameNet:OnMessage(id, protoObj)
    local msgName = ProtoID[id]
    if not msgName then
        print("[GameNet] Unknown Protocol ID: " .. id)
        return
    end

    print("[GameNet] Received: " .. msgName)
    
    local callback = self.callbacks[msgName]
    if callback then
        callback(protoObj)
    else
        print("[GameNet] No callback for: " .. msgName)
    end
end

-- 发送 C# Protobuf 对象
-- msgName: 协议名 (如 "LoginReq")
-- setupFunc: 初始化函数 (可选)，用于给 C# 对象赋值
function GameNet:Send(msgName, setupFunc)
    local pid = Name2ID[msgName]
    if not pid then
        print("[GameNet] Unknown Protocol: " .. msgName)
        return
    end

    -- 创建 C# Protobuf 对象
    -- 假设所有 Proto 类都在 GameFramework.Proto 命名空间下
    local protoType = Proto[msgName]
    if not protoType then
        print("[GameNet] C# Class not found: GameFramework.Proto." .. msgName)
        return
    end
    
    local msgObj = protoType()
    
    -- 如果有初始化逻辑，执行它
    if setupFunc then
        setupFunc(msgObj)
    end

    -- 调用 C# 发送
    self.netMgr:Send(pid, msgObj)
end

function GameNet:RegisterCallback(msgName, func)
    self.callbacks[msgName] = func
end

return GameNet