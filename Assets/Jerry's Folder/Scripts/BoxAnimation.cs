using System;
using UnityEngine;

public class BoxAnimation : MonoBehaviour
{
    [SerializeField] private ParticleSystem pickupParticles;
    [SerializeField] private ParticleSystem[] holdParticles;
    [SerializeField] private ParticleSystem[] throwParticles;

    [SerializeField] private PhysicsObject box;

    private bool wasGrabbed = false;
    private bool wasThrown = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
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
        }
        if (!box.isGrabbed && wasGrabbed)
        {
            foreach (var particle in holdParticles)
            {
                particle.Stop();
            }
        }

        if (box.isThrown && !wasThrown)
        {
            foreach (var particle in throwParticles)
            {
                particle.Play();
            }
        }

        wasGrabbed = box.isGrabbed;
        wasThrown = box.isThrown;
    }

    public void PlayPickupParticles()
    {
        pickupParticles.Play();
    }
}
