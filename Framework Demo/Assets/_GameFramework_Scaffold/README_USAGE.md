# GameFramework Scaffold 使用指南

本脚手架提供了一个基于 Unity 2022 + WebGL + XLua + WebSocket + Protobuf 3 (Google Official) 的高性能游戏底层框架。
请按照以下步骤将其集成到您的新项目中。

## 1. 环境准备
1.  **Unity 版本**: 建议使用 `2022.3.62f3c1` 或更高版本。
2.  **创建项目**: 使用 Unity Hub 创建一个 **3D (Core)** 项目。

## 2. 导入脚手架
1.  将 `Assets/_GameFramework_Scaffold` 文件夹整个复制到新项目的 `Assets` 目录下。

## 3. 安装依赖库 (必须)
本框架依赖 **XLua** 和 **Google.Protobuf**，由于版权和文件体积原因，这些库未包含在脚手架中，需手动安装。

### 3.1 安装 XLua
1.  下载 XLua 最新版 (推荐 v2.1.16+): [XLua Github](https://github.com/Tencent/xLua/releases)
    - **注意**: 请下载包含 `Lua 5.4` 的版本。
2.  解压并将 `Plugins` 和 `XLua` 文件夹复制到项目的 `Assets` 目录下。
3.  **生成代码**: 点击 Unity 菜单栏 `XLua -> Generate Code`。

### 3.2 安装 Google.Protobuf (C# 桥接方案)
为了在 WebGL 平台获得最佳稳定性和工具链统一，我们采用 **Google 官方 Protobuf** 方案。

1.  **下载 DLL 库文件**:
    - 访问 [NuGet Google.Protobuf](https://www.nuget.org/packages/Google.Protobuf/)。
    - 点击右侧 "Download package" 下载 `.nupkg` 文件，改名为 `.zip` 解压。
    - 进入 `lib/netstandard2.0` 目录，找到 `Google.Protobuf.dll`。
    - 将该 DLL 复制到 Unity 项目的 `Assets/Plugins` 目录下。

2.  **下载编译器 (protoc)**:
    - 访问 [Protobuf Releases](https://github.com/protocolbuffers/protobuf/releases)。
    - 下载最新版的 `protoc-xx.x-win64.zip`。
    - 解压并将 `bin/protoc.exe` 放置在电脑任意位置（建议放入系统的 PATH 环境变量，或者放在项目根目录的 `Tools` 文件夹下）。

3.  **生成 C# 协议类**:
    - 在项目根目录创建一个 `Proto` 文件夹，放入你的 `.proto` 文件（例如 `login.proto`）。
    - 打开命令行 (CMD/PowerShell)，运行以下命令：
      ```bash
      path/to/protoc.exe --csharp_out=Assets/Scripts/Network/Proto --proto_path=Proto Proto/login.proto
      ```
    - 这将在 `Assets/Scripts/Network/Proto` 下生成对应的 `.cs` 文件。

4.  **配置 XLua**:
    - 在 XLua 的 `LuaCallCSharp` 列表中添加生成的 Protobuf 类（例如 `LoginReq`），以便 Lua 可以直接访问。

## 4. 运行 Demo
1.  新建一个空场景 (Scene)，命名为 `StartScene`。
2.  在场景中创建一个空 GameObject，命名为 `GameLauncher`。
3.  将 `Assets/_GameFramework_Scaffold/Scripts/Demo/GameLauncher.cs` 脚本挂载到 `GameLauncher` 物体上。
4.  点击 **Play** 运行。

## 5. 预期结果
1.  屏幕上出现 **Login Window** (灰色背景)。
2.  Console 输出 `[Lua] Main Start`。
3.  输入任意账号密码，点击 **LOGIN**。
4.  进入 **Select Server** 界面，点击任意服务器。
5.  进入 **Game Scene**，屏幕中央出现一个白色胶囊体 (PlayerDummy)，并且正在进行缩放呼吸动画。
6.  Console 输出 `[Lua] WS Connected` 和 `[GameNet] Received ... bytes`。

## 6. 常见问题
- **XLua 报错 `LuaEnv` 找不到**: 检查是否执行了 `Generate Code`。
- **WebGL 无法连接 WebSocket**: 确保服务器支持 `ws://` 协议，且浏览器未报 Mixed Content 错误（HTTPS 网页不能连 WS，必须连 WSS）。
- **Protobuf 报错**: 确保 `.proto` 文件使用了 `syntax = "proto3";`。

## 7. 目录结构说明
- `Scripts/Core`: 核心单例 (GameApp, XLuaManager, AssetManager)。
- `Scripts/Network`: 网络底层 (NetworkManager)。
- `Scripts/Demo`: 演示用的 UI 工厂和启动脚本。
- `Resources/Lua`: 所有的 Lua 业务逻辑 (main.lua, GameNet.lua)。