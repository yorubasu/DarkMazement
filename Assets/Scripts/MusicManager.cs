using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    [System.Serializable]
    public class MusicTrack
    {
        public string trackName;
        public AudioClip audioClip;
        [Range(0f, 1f)]
        public float volume = 1f;
        [Range(0.1f, 3f)]
        public float pitch = 1f;
        public bool loop = true;
    }

    [Header("Music Tracks")]
    public List<MusicTrack> musicTracks = new List<MusicTrack>();

    [Header("Default Music")]
    public string defaultMusic = "Default";
    public string voidMusic = "Void"; // Для curPosZ = 9
    public string endMusic = "end";

    [Header("Event Object Music Mapping")]
    public List<EventObjectMusic> eventObjectMusicMap = new List<EventObjectMusic>();

    [System.Serializable]
    public class EventObjectMusic
    {
        public GameObject eventObject;
        public string musicTrackName;
    }

    [Header("UI Sounds")]
    public AudioClip buttonClickSound;
    [Range(0f, 1f)]
    public float uiVolume = 0.7f;

    private AudioSource audioSource;
    private MazementScript mazementScript;
    private string currentTrackName = "";
    private bool isPaused = false;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        mazementScript = FindObjectOfType<MazementScript>();
        if (mazementScript == null)
        {
            Debug.LogError("MazementScript not found in scene!");
        }
    }

    private void Start()
    {
        // Настройка аудио источника по умолчанию
        audioSource.loop = true;
        audioSource.playOnAwake = false;

        // Запуск стандартной музыки
        PlayMusic(defaultMusic);
    }

    private void Update()
    {
        UpdateMusicBasedOnConditions();
    }

    private void UpdateMusicBasedOnConditions()
    {
        if (mazementScript != null && mazementScript.endgame)
        {
            if (currentTrackName != endMusic)
            {
                PlayMusic(endMusic);
            }
            return;
        }
        // Проверка этажа (curPosZ = 9)
        if (mazementScript != null && mazementScript.curPosZ == 9)
        {
            if (currentTrackName != voidMusic)
            {
                PlayMusic(voidMusic);
            }
            return;
        }

        // Проверка активных eventObj
        string eventObjectMusic = GetMusicForActiveEventObject();
        if (!string.IsNullOrEmpty(eventObjectMusic))
        {
            if (currentTrackName != eventObjectMusic)
            {
                PlayMusic(eventObjectMusic);
            }
            return;
        }

        // Стандартная музыка
        if (currentTrackName != defaultMusic)
        {
            PlayMusic(defaultMusic);
        }
    }

    private string GetMusicForActiveEventObject()
    {
        if (mazementScript == null || mazementScript.EventCanvas == null)
            return null;

        foreach (Transform scene in mazementScript.EventCanvas.transform)
        {
            if (scene.gameObject.activeSelf)
            {
                foreach (var mapping in eventObjectMusicMap)
                {
                    if (mapping.eventObject == scene.gameObject)
                    {
                        return mapping.musicTrackName;
                    }
                }
            }
        }

        return null;
    }

    public void PlayMusic(string trackName)
    {
        if (string.IsNullOrEmpty(trackName) || currentTrackName == trackName)
            return;

        MusicTrack track = GetTrackByName(trackName);
        if (track != null && track.audioClip != null)
        {
            audioSource.clip = track.audioClip;
            audioSource.volume = track.volume;
            audioSource.pitch = track.pitch;
            audioSource.loop = track.loop;
            audioSource.Play();

            currentTrackName = trackName;
            Debug.Log($"Now playing: {trackName}");
        }
        else
        {
            Debug.LogWarning($"Music track '{trackName}' not found or audio clip is null!");
        }
    }

    public void PlayButtonSound()
    {
        if (buttonClickSound != null)
        {
            AudioSource.PlayClipAtPoint(buttonClickSound, Camera.main.transform.position, uiVolume);
        }
    }

    public void PlayOneShot(string trackName)
    {
        MusicTrack track = GetTrackByName(trackName);
        if (track != null && track.audioClip != null)
        {
            AudioSource.PlayClipAtPoint(track.audioClip, Camera.main.transform.position, track.volume);
        }
    }

    public void SetVolume(float volume)
    {
        audioSource.volume = Mathf.Clamp01(volume);
    }

    public void SetPitch(float pitch)
    {
        audioSource.pitch = Mathf.Clamp(pitch, 0.1f, 3f);
    }

    public void PauseMusic()
    {
        if (audioSource.isPlaying)
        {
            audioSource.Pause();
            isPaused = true;
        }
    }

    public void ResumeMusic()
    {
        if (isPaused)
        {
            audioSource.UnPause();
            isPaused = false;
        }
    }

    public void StopMusic()
    {
        audioSource.Stop();
        currentTrackName = "";
        isPaused = false;
    }

    public void FadeOut(float duration)
    {
        StartCoroutine(FadeOutCoroutine(duration));
    }

    public void FadeIn(string trackName, float duration)
    {
        StartCoroutine(FadeInCoroutine(trackName, duration));
    }

    private IEnumerator FadeOutCoroutine(float duration)
    {
        float startVolume = audioSource.volume;
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(startVolume, 0f, timer / duration);
            yield return null;
        }

        StopMusic();
        audioSource.volume = startVolume; // Восстанавливаем оригинальную громкость
    }

    private IEnumerator FadeInCoroutine(string trackName, float duration)
    {
        PlayMusic(trackName);
        audioSource.volume = 0f;

        float targetVolume = GetTrackByName(trackName)?.volume ?? 1f;
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(0f, targetVolume, timer / duration);
            yield return null;
        }
    }

    private MusicTrack GetTrackByName(string trackName)
    {
        return musicTracks.Find(track => track.trackName == trackName);
    }

    // Метод для вызова из кнопок UI
    public void OnButtonClick()
    {
        PlayButtonSound();
    }

    // Метод для принудительной смены музыки (например, для событий)
    public void ForcePlayMusic(string trackName)
    {
        PlayMusic(trackName);
    }

    // Метод для получения текущего трека
    public string GetCurrentTrackName()
    {
        return currentTrackName;
    }

    // Метод для проверки, играет ли музыка
    public bool IsMusicPlaying()
    {
        return audioSource.isPlaying;
    }
}