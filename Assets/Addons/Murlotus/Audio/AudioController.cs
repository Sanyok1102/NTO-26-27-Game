using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using static SoundclipType;

[DefaultExecutionOrder(-100)]
public class AudioController : MonoBehaviour
{
    private readonly List<AudioSource> loopSources = new List<AudioSource>();
    private readonly List<AudioSource> sfxSources = new List<AudioSource>();
    private readonly Dictionary<string, AudioClip> loopClips = new Dictionary<string, AudioClip>(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, AudioClip> sfxClips = new Dictionary<string, AudioClip>(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<AudioSource, float> sourceVolumes = new Dictionary<AudioSource, float>();

    [Range(0f, 1f)] public float MusicVolume = 1f;
    [Range(0f, 1f)] public float SFXVolume = 1f;
    
    [SerializeField] private int maxSfxSources = 16;
    
    private const string MusicKey = "vol_music";
    private const string SfxKey = "vol_sfx";

    private void Awake()
    {
        if (G.audio != null && G.audio != this)
        {
            Destroy(gameObject);
            return;
        }

        G.audio = this;
        LoadClips();
        MusicVolume = PlayerPrefs.GetFloat(MusicKey, MusicVolume);
        SFXVolume = PlayerPrefs.GetFloat(SfxKey, SFXVolume);
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);
    }

    private void OnValidate()
    {
        MusicVolume = Mathf.Clamp01(MusicVolume);
        SFXVolume = Mathf.Clamp01(SFXVolume);

        if (Application.isPlaying)
        {
            UpdateMusicVolumes();
            UpdateSFXVolumes();
        }
    }

    private void OnDestroy()
    {
        foreach (AudioSource source in GetComponents<AudioSource>())
        {
            source.DOKill();
        }

        if (G.audio == this)
        {
            G.audio = null;
        }
    }

    private void LoadClips()
    {
        foreach (AudioClip clip in Resources.LoadAll<AudioClip>("Audio/Loops"))
        {
            loopClips[clip.name] = clip;
        }

        foreach (AudioClip clip in Resources.LoadAll<AudioClip>("Audio/SFX"))
        {
            sfxClips[clip.name] = clip;
        }
    }

    public AudioSource PlaySFX(string sfxName, float volume = 1f, float pitch = 1f, float fadeInDuration = 0f, bool loop = false)
    {
        AudioClip clip = GetSFXClip(sfxName);
        if (clip == null)
        {
            Debug.LogWarning($"SFX clip not found: {sfxName}");
            return null;
        }

        return PlaySFX(clip, volume, pitch, fadeInDuration, loop);
    }

    public AudioSource PlaySFX(AudioClip clip, float volume = 1f, float pitch = 1f, float fadeInDuration = 0f, bool loop = false)
    {
        if (clip == null)
        {
            return null;
        }

        AudioSource source = GetFreeSFXSource();
        return PlayOnSource(source, clip, volume, pitch, loop, fadeInDuration, SFX);
    }

    public AudioSource PlayMusic(string clipName, float volume = 1f, bool loop = true, float fadeInDuration = 0f, int sourceIndex = 0)
    {
        AudioClip clip = GetLoopClip(clipName);
        if (clip == null)
        {
            Debug.LogWarning($"Music clip not found: {clipName}");
            return null;
        }

        return PlayMusic(clip, volume, loop, fadeInDuration, sourceIndex);
    }

    public AudioSource PlayMusic(AudioClip clip, float volume = 1f, bool loop = true, float fadeInDuration = 0f, int sourceIndex = 0)
    {
        if (clip == null)
        {
            return null;
        }

        if (sourceIndex < 0)
        {
            sourceIndex = 0;
        }

        AudioSource source = GetLoopSource(sourceIndex);
        return PlayOnSource(source, clip, volume, 1f, loop, fadeInDuration, Music);
    }

    public AudioSource CrossfadeMusic(string clipName, float duration = 1f, float volume = 1f, bool loop = true, int sourceIndex = 0)
    {
        AudioClip clip = GetLoopClip(clipName);
        if (clip == null)
        {
            Debug.LogWarning($"Music clip not found: {clipName}");
            return null;
        }

        return CrossfadeMusic(clip, duration, volume, loop, sourceIndex);
    }

    public AudioSource CrossfadeMusic(AudioClip clip, float duration = 1f, float volume = 1f, bool loop = true, int sourceIndex = 0)
    {
        if (clip == null)
        {
            return null;
        }

        if (sourceIndex < 0)
        {
            sourceIndex = 0;
        }

        AudioSource oldSource = GetLoopSource(sourceIndex);

        if (oldSource.isPlaying && duration > 0f)
        {
            AudioSource newSource = CreateAudioSource();
            loopSources[sourceIndex] = newSource;
            StopSource(oldSource, duration, true);
            return PlayOnSource(newSource, clip, volume, 1f, loop, duration, Music);
        }

        return PlayMusic(clip, volume, loop, duration, sourceIndex);
    }

    public void StopSFX(AudioSource source, float fadeOutDuration = 0f)
    {
        StopSource(source, fadeOutDuration);
    }

    public void StopSFX(string sfxName, float fadeOutDuration = 0f)
    {
        if (string.IsNullOrEmpty(sfxName))
        {
            return;
        }

        foreach (AudioSource source in sfxSources)
        {
            if (source != null && source.isPlaying && source.clip != null &&
                string.Equals(source.clip.name, sfxName, StringComparison.OrdinalIgnoreCase))
            {
                StopSource(source, fadeOutDuration);
            }
        }
    }

    public void StopAllSFX(float fadeOutDuration = 0f)
    {
        foreach (AudioSource source in sfxSources)
        {
            if (source != null && source.isPlaying)
            {
                StopSource(source, fadeOutDuration);
            }
        }
    }

    public void StopMusic(float fadeOutDuration = 0f, int sourceIndex = 0)
    {
        if (sourceIndex < 0 || sourceIndex >= loopSources.Count)
        {
            return;
        }

        StopSource(loopSources[sourceIndex], fadeOutDuration);
    }

    public void StopAllMusic(float fadeOutDuration = 0f)
    {
        foreach (AudioSource source in loopSources)
        {
            if (source != null && source.isPlaying)
            {
                StopSource(source, fadeOutDuration);
            }
        }
    }

    public void RestartMusic(int sourceIndex = 0, float volume = 1f, float fadeInDuration = 0f)
    {
        if (sourceIndex < 0 || sourceIndex >= loopSources.Count)
        {
            return;
        }

        AudioSource source = loopSources[sourceIndex];
        if (source == null || source.clip == null)
        {
            return;
        }

        PlayOnSource(source, source.clip, volume, 1f, source.loop, fadeInDuration, Music);
    }

    public void ChangeMusicVolume(float volume)
    {
        MusicVolume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat(MusicKey, MusicVolume);
        UpdateMusicVolumes();
    }

    public void ChangeSFXVolume(float volume)
    {
        SFXVolume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat(SfxKey, SFXVolume);
        UpdateSFXVolumes();
    }

    public AudioClip GetLoopClip(string loopName)
    {
        if (string.IsNullOrEmpty(loopName))
        {
            return null;
        }

        loopClips.TryGetValue(loopName, out AudioClip clip);
        return clip;
    }

    public AudioClip GetSFXClip(string sfxName)
    {
        if (string.IsNullOrEmpty(sfxName))
        {
            return null;
        }

        sfxClips.TryGetValue(sfxName, out AudioClip clip);
        return clip;
    }

    private AudioSource PlayOnSource(AudioSource source, AudioClip clip, float volume, float pitch, bool loop, float fadeInDuration, SoundclipType type)
    {
        source.DOKill();

        float clampedVolume = Mathf.Clamp01(volume);
        sourceVolumes[source] = clampedVolume;
        float targetVolume = NormalizeVolume(clampedVolume, type);

        source.clip = clip;
        source.loop = loop;
        source.pitch = pitch;
        source.time = 0f;

        if (fadeInDuration > 0f)
        {
            source.volume = 0f;
            source.Play();
            source.DOFade(targetVolume, fadeInDuration).SetUpdate(true);
        }
        else
        {
            source.volume = targetVolume;
            source.Play();
        }

        return source;
    }

    private void StopSource(AudioSource source, float fadeOutDuration, bool destroyOnComplete = false)
    {
        if (source == null)
        {
            return;
        }

        source.DOKill();

        if (fadeOutDuration > 0f && source.isPlaying)
        {
            source.DOFade(0f, fadeOutDuration)
                .SetUpdate(true)
                .OnComplete(() =>
                {
                    if (source == null)
                    {
                        return;
                    }

                    source.Stop();
                    source.clip = null;
                    sourceVolumes.Remove(source);

                    if (destroyOnComplete)
                    {
                        Destroy(source);
                    }
                });
        }
        else
        {
            source.Stop();
            source.clip = null;
            sourceVolumes.Remove(source);

            if (destroyOnComplete)
            {
                Destroy(source);
            }
        }
    }

    private void UpdateMusicVolumes()
    {
        foreach (AudioSource source in loopSources)
        {
            if (source != null && source.isPlaying && !DOTween.IsTweening(source))
            {
                float baseVolume = sourceVolumes.TryGetValue(source, out float v) ? v : 1f;
                source.volume = NormalizeVolume(baseVolume, Music);
            }
        }
    }

    private void UpdateSFXVolumes()
    {
        foreach (AudioSource source in sfxSources)
        {
            if (source != null && source.isPlaying && !DOTween.IsTweening(source))
            {
                float baseVolume = sourceVolumes.TryGetValue(source, out float v) ? v : 1f;
                source.volume = NormalizeVolume(baseVolume, SFX);
            }
        }
    }

    private AudioSource GetLoopSource(int index)
    {
        while (loopSources.Count <= index)
        {
            loopSources.Add(CreateAudioSource());
        }

        return loopSources[index];
    }

    private AudioSource GetFreeSFXSource()
    {
        foreach (AudioSource source in sfxSources)
            if (source != null && !source.isPlaying)
                return source;

        if (sfxSources.Count >= maxSfxSources)
            return sfxSources[0];

        AudioSource newSource = CreateAudioSource();
        sfxSources.Add(newSource);
        return newSource;
    }

    private AudioSource CreateAudioSource()
    {
        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        return source;
    }

    private float NormalizeVolume(float volume, SoundclipType type)
    {
        if (type == Music)
        {
            return Mathf.Clamp01(volume) * MusicVolume;
        }

        if (type == SFX)
        {
            return Mathf.Clamp01(volume) * SFXVolume;
        }

        return Mathf.Clamp01(volume);
    }
}

public enum SoundclipType
{
    SFX,
    Music
}