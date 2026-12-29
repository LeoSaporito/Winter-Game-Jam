using System;
using UnityEngine;

public class PlayerThrow : MonoBehaviour
{
    [SerializeField] private PlayerGrab playerGrab;
    [SerializeField] private PlayerMovement playerMovement;

    public bool isCharging;
    public bool isThrowing;

    public float powerIncrementSpeed;
    public float throwPower;
    public float maxPower;

    private void Awake()
    {
        playerGrab = GetComponent<PlayerGrab>();
        playerMovement = GetComponentInParent<PlayerMovement>();
    }
    private void Update()
    {
        if (isCharging)
        {
            ChargeThrow();

            return;
        }

        if (isThrowing)
        {
            ThrowObj();
        }
    }
    private void ChargeThrow()
    {
        if (throwPower < maxPower)
        {
            throwPower += Time.deltaTime * powerIncrementSpeed;
        }
        else if (throwPower >= maxPower)
        {
            throwPower = maxPower;
        }
    }
    private void ThrowObj()
    {
        if (playerGrab.grabbedObj != null)
        {
            PhysicsObject physicsObjectObj = playerGrab.grabbedObj.GetComponent<PhysicsObject>();
            
            playerGrab.isGrabbing = false;
            
            if (physicsObjectObj.throwCoroutine == null)
            {
                physicsObjectObj.ThrowObj(throwPower, playerMovement.direction);                
            }

            throwPower = 0f;
        }
    }
}
