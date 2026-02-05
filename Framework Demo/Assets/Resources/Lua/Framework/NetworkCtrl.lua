-- 网络控制器 (单例)
local NetworkCtrl = Class("NetworkCtrl")

local CS_NetworkManager = CS.GameFramework.GameApp.Instance.NetManager
local CS_DemoNetworkHelper = CS.GameFramework.Demo.DemoNetworkHelper

function NetworkCtrl:ctor()
    self.connected = false
    self.callbacks = {} -- msgId -> callback
    
    -- 绑定 C# 事件
    CS_NetworkManager.OnConnect = function() self:OnConnect() end
    CS_NetworkManager.OnClose = function() self:OnClose() end
    CS_NetworkManager.OnMessageObj = function(id, msg) self:OnMessage(id, msg) end
    CS_NetworkManager.OnError = function(err) self:OnError(err) end
end

function NetworkCtrl:Connect(url)
    CS_NetworkManager:Connect(url)
end

function NetworkCtrl:Send(protoId, msgTable)
    -- 注意：这里需要构造 C# 的 Protobuf 对象
    -- 为了简化，我们假设 msgTable 已经是 C# 对象，或者我们在这里做转换
    -- 在实际项目中，通常由 Lua Protobuf 库处理，或者 C# 层处理 LuaTable -> Proto 转换
    -- 这里演示直接传递 C# 对象 (由业务层创建)
    CS_NetworkManager:Send(protoId, msgTable)
end

function NetworkCtrl:Register(protoId, callback)
    self.callbacks[protoId] = callback
end

function NetworkCtrl:OnConnect()
    print("[Lua] Network Connected")
    self.connected = true
    -- 可以在这里分发事件
end

function NetworkCtrl:OnClose()
    print("[Lua] Network Closed")
    self.connected = false
end

function NetworkCtrl:OnError(err)
    print("[Lua] Network Error: " .. tostring(err))
end

function NetworkCtrl:OnMessage(id, msg)
    -- print("[Lua] Recv Proto: " .. id)
    local cb = self.callbacks[id]
    if cb then
        cb(msg)
    end
end

return NetworkCtrl