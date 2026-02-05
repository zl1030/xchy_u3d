# GameFramework Scaffold

这是一个基于 HybridCLR + XLua 的 Unity 游戏框架脚手架。

## 常见问题 (FAQ)

### 1. 编译报错: Arial.ttf is no longer a valid built in font
**现象**:
Unity 2022+ 版本移除了内置的 `Arial.ttf`，导致 `Resources.GetBuiltinResource<Font>("Arial.ttf")` 报错。

**解决方案**:
请使用 `LegacyRuntime.ttf` 替代，或者自行导入一个字体文件。
本框架的 `DemoResourceGenerator.cs` 已做兼容处理，优先加载 `LegacyRuntime.ttf`。

```csharp
// 兼容代码示例
text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
if (text.font == null) text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
```

### 2. 运行时报错: LuaException: ... global \u0027Class\u0027
**现象**:
`require("Framework.Class")` 返回 boolean 值而不是 function。

**解决方案**:
确保 `Class.lua` 文件末尾显式返回了 `Class` 函数。
```lua
return Class
```

### 3. [AssetManager] 404 Not Found (Editor Mode)
**现象**:
编辑器下运行尝试下载 AssetBundle 失败。

**解决方案**:
框架已更新 `AssetManager.cs`，在 `#if UNITY_EDITOR` 宏下直接使用 `AssetDatabase` 加载资源，无需打包 Bundle。

## 快速开始

1. 打开 `Assets/Scenes/boot.unity` (如果不存在请创建，或直接使用含 `GameApp` 的场景)。
2. 确保场景中有 `GameApp` 挂载在物体上。
3. 点击菜单栏 `XLua -> Generate Code`。
4. 运行游戏。
