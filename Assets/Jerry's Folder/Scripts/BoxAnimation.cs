using System;
using System.Collections;
using UnityEngine;

public class BoxAnimation : MonoBehaviour
{
    [SerializeField] private ParticleSystem pickupParticles;
    [SerializeField] private ParticleSystem[] holdParticles;
    [SerializeField] private ParticleSystem[] throwParticles;

    [SerializeField] private PhysicsObject box;

    [SerializeField] private AudioClip pickupSfx;
    [SerializeField] private AudioSource dragSfx;
    [SerializeField] private float fadeInRate;
    [SerializeField] private float fadeOutRate;

    private Coroutine fadeToTarget;


    private bool wasGrabbed = false;
    private bool wasThrown = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dragSfx.volume = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        if (box.isGrabbed && !wasGrabbed)
        {
            foreach (var particle in holdParticles)
            {
                particle.Play();
            }
            pickupParticles.Play();

            SoundManager.instance.PlaySoundClip(pickupSfx, transform, .2f);
            FadeVolume(dragSfx, .5f, .3f);
        }
        if (!box.isGrabbed && wasGrabbed)
        {
            foreach (var particle in holdParticles)
            {
                particle.Stop();
            }
            FadeVolume(dragSfx, 0, 1f);
        }

        if (box.isThrown && !wasThrown)
        {
            foreach (var particle in throwParticles)
            {
                particle.Play();
            }
            FadeVolume(dragSfx, 0, 2f);
        }

        wasGrabbed = box.isGrabbed;
        wasThrown = box.isThrown;
    }

    public void FadeVolume(AudioSource audioSource, float targetVolume, float duration)
    {
        if (fadeToTarget != null)
            StopCoroutine(fadeToTarget);

        fadeToTarget = StartCoroutine(FadeToTarget(audioSource, targetVolume, duration));
    }

    IEnumerator FadeToTarget(AudioSource audioSource, float targetVolume, float duration)
    {
        float currentVolume = audioSource.volume;
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(currentVolume, targetVolume, timer / duration);
            yield return null;
        }

        audioSource.volume = targetVolume;
        fadeToTarget = null;
    }
}
