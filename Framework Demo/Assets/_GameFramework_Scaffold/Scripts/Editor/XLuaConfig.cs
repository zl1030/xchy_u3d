using System;
using System.Collections.Generic;
using System.Reflection;
using XLua;

namespace GameFramework.Editor
{
    public static class XLuaConfig
    {
        // 动态过滤所有带 Span/ReadOnlySpan 参数的方法
        // 这些类型是 ref struct，不能作为泛型参数，会导致 XLua 生成代码报错
        [BlackList]
        public static Func<MemberInfo, bool> MethodFilter = (memberInfo) =>
        {
            if (memberInfo is MethodInfo methodInfo)
            {
                foreach (var param in methodInfo.GetParameters())
                {
                    // 检查参数类型是否是 Span 或 ReadOnlySpan
                    string typeName = param.ParameterType.Name;
                    if (typeName.Contains("Span") || param.ParameterType.IsByRefLike) 
                    {
                        return true;
                    }
                }
            }
            return false;
        };

        [BlackList]
        public static List<List<string>> BlackList = new List<List<string>>()
        {
            new List<string>(){"UnityEngine.Texture", "imageContentsHash"},
            new List<string>(){"UnityEngine.Input", "IsJoystickPreconfigured", "System.String"},
            new List<string>(){"UnityEngine.MeshRenderer", "scaleInLightmap"},
            new List<string>(){"UnityEngine.ParticleSystemRenderer", "supportsMeshInstancing"},
            new List<string>(){"UnityEngine.UI.Graphic", "OnRebuildRequested"},
            new List<string>(){"UnityEngine.UI.Text", "OnRebuildRequested"},
        };

        // 配置 LuaCallCSharp 列表
        [LuaCallCSharp]
        public static List<Type> LuaCallCSharp
        {
            get
            {
                var list = new List<Type>()
                {
                    // 常用 Unity 类型
                    typeof(UnityEngine.GameObject),
                    typeof(UnityEngine.Transform),
                    typeof(UnityEngine.Time),
                    typeof(UnityEngine.Debug),
                    // 框架核心类
                    typeof(GameFramework.NetworkManager),
                    typeof(GameFramework.AssetManager),
                    typeof(GameFramework.TimeManager),
                    typeof(GameFramework.SoundManager),
                    typeof(GameFramework.HotFixManager),
                };

                // --- 自动扫描 Protobuf 生成类 ---
                // 扫描 Assembly-CSharp 程序集
                try 
                {
                    var assembly = Assembly.Load("Assembly-CSharp");
                    foreach (var type in assembly.GetTypes())
                    {
                        // 过滤规则：
                        // 1. 位于 GameFramework.Proto 命名空间下
                        // 2. 且实现了 Google.Protobuf.IMessage 接口
                        if (type.Namespace == "GameFramework.Proto" && type.GetInterface("Google.Protobuf.IMessage") != null)
                        {
                            list.Add(type);
                        }
                    }
                }
                catch { } // 防止编辑器环境未编译 Assembly-CSharp 时报错

                return list;
            }
        }

        // 配置 CSharpCallLua 列表 (用于 C# 委托回调 Lua 函数)
        [CSharpCallLua]
        public static List<Type> CSharpCallLua
        {
            get
            {
                var list = new List<Type>()
                {
                    typeof(Action),
                    typeof(Action<string>),
                    typeof(Action<byte[]>),
                    typeof(UnityEngine.Events.UnityAction),
                };

                // --- 自动扫描 Assembly-CSharp 中的委托 ---
                try
                {
                    var assembly = Assembly.Load("Assembly-CSharp");
                    foreach (var type in assembly.GetTypes())
                    {
                        // 1. 扫描所有 [LuaCallCSharp] 标记的类 (如 NetworkManager)
                        // 或者简单点，扫描所有 GameFramework 命名空间下的类
                        if (type.Namespace != null && type.Namespace.StartsWith("GameFramework"))
                        {
                            // 扫描 public 字段
                            foreach (var field in type.GetFields(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static))
                            {
                                if (typeof(Delegate).IsAssignableFrom(field.FieldType))
                                {
                                    if (!list.Contains(field.FieldType))
                                    {
                                        list.Add(field.FieldType);
                                    }
                                }
                            }

                            // 扫描 public 属性
                            foreach (var prop in type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static))
                            {
                                if (typeof(Delegate).IsAssignableFrom(prop.PropertyType))
                                {
                                    if (!list.Contains(prop.PropertyType))
                                    {
                                        list.Add(prop.PropertyType);
                                    }
                                }
                            }
                        }
                    }
                }
                catch { }

                return list;
            }
        }
    }
}