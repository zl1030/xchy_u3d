using UnityEngine;
using System.Diagnostics;

namespace GameFramework
{
    public enum LogLevel
    {
        Debug = 0,
        Info = 1,
        Warning = 2,
        Error = 3,
        None = 99
    }

    public interface ILogHelper
    {
        void Log(LogLevel level, object message);
    }

    public static class GameLogger
    {
        private static ILogHelper _helper = new UnityLogHelper();
        public static LogLevel FilterLevel = LogLevel.Debug;

        public static void SetHelper(ILogHelper helper)
        {
            _helper = helper;
        }

        [Conditional("ENABLE_LOG")]
        public static void Debug(object message)
        {
            if (FilterLevel <= LogLevel.Debug)
                _helper?.Log(LogLevel.Debug, message);
        }

        [Conditional("ENABLE_LOG")]
        public static void Info(object message)
        {
            if (FilterLevel <= LogLevel.Info)
                _helper?.Log(LogLevel.Info, message);
        }

        public static void Warning(object message)
        {
            if (FilterLevel <= LogLevel.Warning)
                _helper?.Log(LogLevel.Warning, message);
        }

        public static void Error(object message)
        {
            if (FilterLevel <= LogLevel.Error)
                _helper?.Log(LogLevel.Error, message);
        }
    }

    public class UnityLogHelper : ILogHelper
    {
        public void Log(LogLevel level, object message)
        {
            switch (level)
            {
                case LogLevel.Debug:
                case LogLevel.Info:
                    UnityEngine.Debug.Log($"[{level}] {message}");
                    break;
                case LogLevel.Warning:
                    UnityEngine.Debug.LogWarning($"[{level}] {message}");
                    break;
                case LogLevel.Error:
                    UnityEngine.Debug.LogError($"[{level}] {message}");
                    break;
            }
        }
    }
}