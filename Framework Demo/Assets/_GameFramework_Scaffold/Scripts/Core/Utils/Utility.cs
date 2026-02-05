using UnityEngine;
using System;
using System.IO;
using System.IO.Compression;

namespace GameFramework
{
    public static class Utility
    {
        // ---------------- Random Helper ----------------
        
        // 确定性随机数生成器 (Deterministic RNG)
        private static System.Random _random = new System.Random();

        public static void SetSeed(int seed)
        {
            _random = new System.Random(seed);
        }

        public static int RandomInt(int min, int max)
        {
            return _random.Next(min, max);
        }

        public static float RandomFloat()
        {
            return (float)_random.NextDouble();
        }

        // ---------------- Zip Helper ----------------

        public static byte[] GZipCompress(byte[] data)
        {
            using (MemoryStream outStream = new MemoryStream())
            {
                using (GZipStream gzip = new GZipStream(outStream, CompressionMode.Compress))
                {
                    gzip.Write(data, 0, data.Length);
                }
                return outStream.ToArray();
            }
        }

        public static byte[] GZipDecompress(byte[] compressedData)
        {
            using (MemoryStream inStream = new MemoryStream(compressedData))
            using (GZipStream gzip = new GZipStream(inStream, CompressionMode.Decompress))
            using (MemoryStream outStream = new MemoryStream())
            {
                gzip.CopyTo(outStream);
                return outStream.ToArray();
            }
        }
    }
}