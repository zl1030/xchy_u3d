using UnityEngine;
using System.Collections.Generic;
using XLua;

namespace GameFramework
{
    [LuaCallCSharp]
    public class SoundManager : MonoBehaviour
    {
        private AudioSource _bgmSource;
        private AudioSource _sfxSource;
        
        // 音量设置 (0~1)
        public float MusicVolume { get; set; } = 1.0f;
        public float SoundVolume { get; set; } = 1.0f;

        public void Initialize()
        {
            _bgmSource = gameObject.AddComponent<AudioSource>();
            _bgmSource.loop = true;
            _bgmSource.playOnAwake = false;

            _sfxSource = gameObject.AddComponent<AudioSource>();
            _sfxSource.loop = false;
            _sfxSource.playOnAwake = false;

            Debug.Log("[SoundManager] 已初始化");
        }

        public async void PlayMusic(string bundleName, string assetName)
        {
            var clip = await AssetManager.Instance.LoadAssetAsync<AudioClip>(bundleName, assetName);
            if (clip != null)
            {
                _bgmSource.clip = clip;
                _bgmSource.volume = MusicVolume;
                _bgmSource.Play();
            }
            else
            {
                Debug.LogError($"[SoundManager] 无法加载音乐: {assetName}");
            }
        }

        public void StopMusic()
        {
            _bgmSource.Stop();
        }

        public async void PlaySound(string bundleName, string assetName)
        {
            var clip = await AssetManager.Instance.LoadAssetAsync<AudioClip>(bundleName, assetName);
            if (clip != null)
            {
                _sfxSource.PlayOneShot(clip, SoundVolume);
            }
        }

        public void SetMusicVolume(float volume)
        {
            MusicVolume = Mathf.Clamp01(volume);
            if (_bgmSource != null) _bgmSource.volume = MusicVolume;
        }

        public void SetSoundVolume(float volume)
        {
            SoundVolume = Mathf.Clamp01(volume);
        }
    }
}