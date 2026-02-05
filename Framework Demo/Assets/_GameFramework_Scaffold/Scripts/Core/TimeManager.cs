using UnityEngine;
using XLua;

namespace GameFramework
{
    [LuaCallCSharp]
    public class TimeManager : MonoBehaviour
    {
        private float _timeScale = 1.0f;
        private bool _isPaused = false;

        // 游戏逻辑时间 (受暂停和缩放影响)
        public float DeltaTime => _isPaused ? 0f : Time.deltaTime * _timeScale;
        
        // 真实时间 (仅受 Unity Time.timeScale 影响，通常用于 UI)
        public float UnscaledDeltaTime => Time.unscaledDeltaTime;

        // 游戏运行总时长 (受缩放影响)
        public float GameTime { get; private set; }

        public float TimeScale 
        {
            get => _timeScale;
            set => SetTimeScale(value);
        }

        public bool IsPaused => _isPaused;

        public void SetTimeScale(float scale)
        {
            _timeScale = Mathf.Max(0f, scale);
        }

        public void Pause()
        {
            _isPaused = true;
        }

        public void Resume()
        {
            _isPaused = false;
        }

        private void Update()
        {
            if (!_isPaused)
            {
                GameTime += DeltaTime;
            }
        }
    }
}