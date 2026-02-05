using System;
using System.Collections.Generic;
using UnityEngine;
using Google.Protobuf;

namespace GameFramework.Demo
{
    public class DemoNetworkHelper : INetworkProtocolHelper
    {
        private Dictionary<int, Type> _idToType = new Dictionary<int, Type>();
        private Dictionary<Type, int> _typeToId = new Dictionary<Type, int>();

        public void Initialize()
        {
            // 注册协议 (实际项目中可自动生成)
            Register(1001, typeof(GameFramework.Proto.LoginReq));
            Register(1002, typeof(GameFramework.Proto.LoginRes));
            Debug.Log("[DemoNetworkHelper] Initialized.");
        }

        private void Register(int id, Type type)
        {
            if (!_idToType.ContainsKey(id))
            {
                _idToType.Add(id, type);
                _typeToId.Add(type, id);
            }
        }

        public Type GetTypeById(int id)
        {
            _idToType.TryGetValue(id, out Type type);
            return type;
        }

        public int GetIdByType(Type type)
        {
            _typeToId.TryGetValue(type, out int id);
            return id;
        }

        public byte[] Serialize(object message)
        {
            IMessage pbMsg = message as IMessage;
            if (pbMsg != null)
            {
                return pbMsg.ToByteArray();
            }
            return null;
        }

        public object Deserialize(Type type, byte[] bytes)
        {
            try
            {
                var parserProp = type.GetProperty("Parser", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
                if (parserProp != null)
                {
                    var parser = parserProp.GetValue(null);
                    var parseMethod = parser.GetType().GetMethod("ParseFrom", new Type[] { typeof(byte[]) });
                    return parseMethod.Invoke(parser, new object[] { bytes });
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"[DemoNetworkHelper] Deserialize Error: {ex}");
            }
            return null;
        }
    }
}