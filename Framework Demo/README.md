# GameFramework Demo

基于 Unity 2022 + WebGL + XLua + WebSocket + Protobuf 3 的高性能游戏客户端框架演示项目。

## 1. 技术栈 (Tech Stack)

- **核心引擎**: Unity 2022.3.62f3c1 (WebGL Platform)
- **脚本语言**: C# (底层框架) + Lua (业务逻辑，基于 XLua 5.4)
- **网络协议**: 
  - WebSocket (长连接)
  - Protobuf 3 (Google Official C# CodeGen)
- **资源管理**: AssetBundle + UnityWebRequest (异步加载)
- **热更新**: 基于 HTTP 的版本对比与差异下载

## 2. Protobuf 工作流

本项目使用 Google 官方的 `protoc` 工具生成 C# 代码，以确保 WebGL 平台的最佳兼容性。

### 2.1 目录说明
- **Proto 源文件**: `[ProjectRoot]/Proto/` (例如 `login.proto`)
- **生成的 C# 代码**: `[ProjectRoot]/Assets/Scripts/Network/Proto/`
- **Protoc 工具**: `[ProjectRoot]/Tools/protoc-29.6-win64/bin/protoc.exe` (需自行下载放置)

### 2.2 如何生成代码
请在项目根目录打开命令行 (CMD/PowerShell)，执行以下命令：

```powershell
# 示例：编译 login.proto
Tools/protoc-29.6-win64/bin/protoc.exe --csharp_out=Assets/Scripts/Network/Proto --proto_path=Proto Proto/login.proto
```

### 2.3 生成后的步骤
1. 回到 Unity 等待编译完成。
2. 确保 `Assets/Scripts/Network/Proto` 下的类 (如 `LoginReq`) 已生成。
3. 点击菜单栏 **XLua -> Generate Code**，更新 Lua 绑定。
4. 在 Lua 中即可使用 `CS.GameFramework.Proto.LoginReq`。

## 3. 快速开始 (Quick Start)

1. **环境配置**:
   - 安装 Unity 2022.3.62f3c1。
   - 确保已安装 XLua (Assets/Plugins & Assets/XLua)。
   - 确保已安装 Google.Protobuf.dll (Assets/Plugins)。

2. **运行演示**:
   - 打开场景 `StartScene` (如果没有请新建并挂载 `GameLauncher` 脚本)。
   - 点击 Play。
   - 体验登录 -> 选服 -> 进入 3D 场景的完整流程。

## 4. 目录结构
- `Assets/_GameFramework_Scaffold/`: 框架核心代码
  - `Scripts/Core`: 单例管理器
  - `Scripts/Network`: 网络层
  - `Scripts/Demo`: 演示逻辑
  - `Resources/Lua`: Lua 脚本
- `Assets/Scripts/Network/Proto/`: Protobuf 生成的 C# 代码
