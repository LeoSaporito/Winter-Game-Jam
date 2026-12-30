using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
    [Header("Audio Source")]
    [SerializeField] private AudioSource musicSource;

    [Header("Audio Clips")]
    [SerializeField] private List<AudioClip> musicList = new List<AudioClip>();
    [SerializeField] private string activeScene;

    [Header("Fade Settings")]
    [SerializeField] private float fadeDuration = 1.0f;
    [SerializeField] private float targetVolume = 1.0f;

    private Coroutine fadeCoroutine;

    private void Awake()
    {
        int numberOfMusicManager = FindObjectsByType<MusicManager>(FindObjectsSortMode.None).Length;

        if (numberOfMusicManager > 1)
        {
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }
    }

    private void Start()
    {
        ChangeMusicTrack();
    }
    private void Update()
    {
        string currentSceneName = SceneManager.GetActiveScene().name;

        bool changedScene = currentSceneName != activeScene;

        if (changedScene)
        {
            ChangeMusicTrack();
        }
    }

    public void ChangeMusicTrack()
    {
        activeScene = SceneManager.GetActiveScene().name;
        AudioClip nextClip = null;

        //print("Active Scene: " + activeScene);
        
        switch (activeScene)
        {
            case "Title":
                nextClip = musicList[0];
                break;
            case "Level Select":
                nextClip = musicList[0];
                break;
            case "Level 1":
                nextClip = musicList[1];
                break;
            case "Level 2":
                nextClip = musicList[2];
                break;
            case "Level 3":
                nextClip = musicList[3];
                break;
            case "Level 4":
                nextClip = musicList[4];
                break;
        }

        if (nextClip == null || musicSource.clip == nextClip) return;

        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
        }

        fadeCoroutine = StartCoroutine(FadeTrack(nextClip));
    }

    private IEnumerator FadeTrack(AudioClip newClip)
    {
        float halfDuration = fadeDuration / 2f;

        if (musicSource.isPlaying && musicSource.volume > 0f)
        {
            float startVolume = musicSource.volume;
            float timer = 0f;

            while (timer < halfDuration)
            {
                timer += Time.unscaledDeltaTime;
                musicSource.volume = Mathf.Lerp(startVolume, 0f, timer / halfDuration);
                yield return null;
            }
        }

        musicSource.volume = 0f;
        musicSource.clip = newClip;
        musicSource.Play();

        float fadeInTimer = 0f;
        while (fadeInTimer < halfDuration)
        {
            fadeInTimer += Time.unscaledDeltaTime;
            musicSource.volume = Mathf.Lerp(0f, targetVolume, fadeInTimer / halfDuration);
            yield return null;
        }

        musicSource.volume = targetVolume;
        fadeCoroutine = null;
    }
}
