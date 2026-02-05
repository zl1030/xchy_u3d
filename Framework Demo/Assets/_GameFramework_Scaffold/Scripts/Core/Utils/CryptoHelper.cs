using System;
using System.Text;
using System.Security.Cryptography;

namespace GameFramework
{
    public static class CryptoHelper
    {
        // 简单的 XOR 混淆
        public static byte[] Xor(byte[] data, byte key)
        {
            if (data == null) return null;
            byte[] result = new byte[data.Length];
            for (int i = 0; i < data.Length; i++)
            {
                result[i] = (byte)(data[i] ^ key);
            }
            return result;
        }

        // AES 加密 (CBC模式, PKCS7填充)
        public static byte[] AesEncrypt(byte[] data, string key, string iv)
        {
            try
            {
                using (Aes aes = Aes.Create())
                {
                    aes.Key = Encoding.UTF8.GetBytes(key); // 确保Key长度符合要求 (16/24/32)
                    aes.IV = Encoding.UTF8.GetBytes(iv);   // 确保IV长度 (16)
                    aes.Mode = CipherMode.CBC;
                    aes.Padding = PaddingMode.PKCS7;

                    using (ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV))
                    {
                        return encryptor.TransformFinalBlock(data, 0, data.Length);
                    }
                }
            }
            catch (Exception e)
            {
                UnityEngine.Debug.LogError($"[CryptoHelper] Encrypt Error: {e.Message}");
                return null;
            }
        }

        // AES 解密
        public static byte[] AesDecrypt(byte[] data, string key, string iv)
        {
            try
            {
                using (Aes aes = Aes.Create())
                {
                    aes.Key = Encoding.UTF8.GetBytes(key);
                    aes.IV = Encoding.UTF8.GetBytes(iv);
                    aes.Mode = CipherMode.CBC;
                    aes.Padding = PaddingMode.PKCS7;

                    using (ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV))
                    {
                        return decryptor.TransformFinalBlock(data, 0, data.Length);
                    }
                }
            }
            catch (Exception e)
            {
                UnityEngine.Debug.LogError($"[CryptoHelper] Decrypt Error: {e.Message}");
                return null;
            }
        }
    }
}