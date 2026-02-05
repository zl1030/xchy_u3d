# GameFramework Documentation

## 1. 架构概述

本项目采用 **HybridCLR (C#) + XLua** 的混合架构，旨在提供高性能的核心层与高灵活性的业务层。

### 核心分层
- **Native Core (C#)**: 负责底层基础设施，如网络、资源、音频、时间、FSM 等。
- **Script Logic (Lua)**: 负责具体的游戏业务逻辑，UI 交互等。

### 目录结构
```
Assets/
  _GameFramework_Scaffold/
    Scripts/
      Core/           # 核心模块 (Fsm, Event, Network, Resource...)
      Editor/         # 编辑器扩展 (XLuaConfig...)
      Demo/           # 演示代码 (可移除)
  Resources/
    Lua/
      Framework/      # Lua 框架层 (Class, View, Managers...)
      Game/           # 游戏业务逻辑
```

## 2. 核心模块

### 2.1 流程管理 (Procedure)
基于 FSM 实现的全局流程控制。
- `ProcedureLaunch`: 启动流程，初始化平台、网络协议、Lua 环境。
- `ProcedureChangeScene`: 场景切换流程，处理 Loading、GC、资源卸载。
- `ProcedureMain`: 主游戏循环。

### 2.2 网络系统 (Network)
- **NetworkManager**: 基于 `ClientWebSocket`，支持异步连接、发送、接收。
- **INetworkProtocolHelper**: 协议解耦接口，支持注入不同的协议序列化实现 (Protobuf)。
- **线程安全**: 所有网络消息和事件均通过队列调度到主线程执行。

### 2.3 资源管理 (Asset)
- **AssetManager**: 统一资源加载接口，支持 `LoadAssetAsync<T>`。
- **适配器模式**: 可扩展支持 AssetBundle 或 Addressables。

### 2.4 UI 系统
- **UIManager**: 统一 UI 管理入口。
- **IUIAdapter**: UI 适配接口，支持切换 UGUI / FairyGUI / NGUI。
- **Lua View**: 提供 `View` 基类，封装窗口生命周期。

### 2.5 事件系统
- **EventManager**: C# 侧全局事件总线，支持泛型广播。

## 3. Lua 框架

### 3.1 面向对象
提供 `Class(classname, super)` 实现类继承机制。

### 3.2 MVC 架构
- **Controller**: 负责业务逻辑、网络消息处理、数据状态维护。
- **View**: 负责 UI 显示、用户输入交互。
- **Model**: (可选) 数据模型。

### 3.3 示例代码
```lua
-- 定义 Controller
local MyCtrl = Class("MyCtrl")
function MyCtrl:ctor()
    self.view = MyView.New(self)
end

-- 定义 View
local MyView = Class("MyView", require("Framework.View"))
function MyView:OnOpen()
    print("Window Opened")
end
```

## 4. 最佳实践

### 4.1 新增业务模块
1. 在 `Assets/Resources/Lua/Game` 下创建模块目录。
2. 创建 `Ctrl` 和 `View` 脚本。
3. 在 `main.lua` 或流程中初始化 `Ctrl`。

### 4.2 协议定义
1. 使用 Protobuf 定义协议。
2. 生成 C# 代码到 `Assets/Scripts/Proto`。
3. 在 `DemoNetworkHelper` (或自定义 Helper) 中注册协议映射。

### 4.3 跨语言调用
- C# 调用 Lua: 使用 `XLuaManager` 或 `LuaCallCSharp` 委托。
- Lua 调用 C#: 直接访问 `CS.Namespace.Class`，尽量减少频繁交互。

## 5. 性能优化
- **网络层**: 使用字节数组池复用 Buffer (TODO)。
- **Lua**: 避免在 Update 中频繁通过 C# 接口访问 Unity 组件，应缓存引用。
- **GC**: 场景切换时手动触发 GC (`ProcedureChangeScene`)。
