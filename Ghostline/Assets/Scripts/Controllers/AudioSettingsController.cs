using System;
using UnityEngine;
using UnityEngine.Audio;

namespace Ghostline
{
    public class AudioSettingsController : MonoBehaviour
    {
        [SerializeField] private AudioMixer targetMixer;
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioClip beamShotClip;
        [SerializeField] private AudioClip ghostRevealClip;
        [SerializeField] private AudioClip playerHitClip;
        [SerializeField] private string musicVolumeParameter = "MusicVolume";
        [SerializeField] private string sfxVolumeParameter = "SfxVolume";

        private void Awake()
        {
            float savedMusic = PlayerPrefs.GetFloat(musicVolumeParameter, 0.8f);
            float savedSfx = PlayerPrefs.GetFloat(sfxVolumeParameter, 0.8f);
            SetMusicVolume(savedMusic);
            SetSfxVolume(savedSfx);
        } 

        public void SetMusicVolume(float linearVolume)
        {
            float clamped = Mathf.Clamp(linearVolume, 0.0001f, 1f);
            float decibels = Mathf.Log10(clamped) * 20f;
            if (targetMixer != null) targetMixer.SetFloat(musicVolumeParameter,decibels);
            // if (musicSource != null) musicSource.volume = clamped;
            PlayerPrefs.SetFloat(musicVolumeParameter, clamped);
        }

        public void SetSfxVolume(float linearVolume)
        {
            float clamped = Mathf.Clamp(linearVolume, 0.0001f, 1f);
            float decibels = Mathf.Log10(clamped) * 20f;
            if(targetMixer != null) targetMixer.SetFloat(sfxVolumeParameter, decibels);
            // if(sfxSource != null) sfxSource.volume = clamped;
            PlayerPrefs.SetFloat(sfxVolumeParameter, clamped);
        }

        public void PlayBeamShotSound() => PlaySingleEffect(beamShotClip);
        public void PlayGhostRevealSound() => PlaySingleEffect(ghostRevealClip);
        public void PlayPlayerHitSound() => PlaySingleEffect(playerHitClip);

        private void PlaySingleEffect(AudioClip clip)
        {
            if(sfxSource != null && clip != null) sfxSource.PlayOneShot(clip);
        }

    }
}