using System;
using System.Collections.Generic;

namespace GameFramework
{
    public interface INetworkProtocolHelper
    {
        /// <summary>
        /// 初始化协议映射
        /// </summary>
        void Initialize();

        /// <summary>
        /// 根据协议 ID 获取类型
        /// </summary>
        Type GetTypeById(int id);

        /// <summary>
        /// 根据类型获取协议 ID
        /// </summary>
        int GetIdByType(Type type);

        /// <summary>
        /// 序列化消息
        /// </summary>
        byte[] Serialize(object message);

        /// <summary>
        /// 反序列化消息
        /// </summary>
        object Deserialize(Type type, byte[] bytes);
    }
}