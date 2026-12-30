using System;
using System.Collections;
using UnityEngine;

public class PlayerThrow : MonoBehaviour
{
    [SerializeField] private PlayerGrab playerGrab;
    [SerializeField] private PlayerMovement playerMovement;


    public bool isCharging;
    public bool isThrowing;

    [Header("Power Meter")]
    [SerializeField] private GameObject powerMeterPrefab;
    [SerializeField] private GameObject spawnedMeterObj;
    [SerializeField] private Vector3 meterSpawnOffset;
    public float destroyDelay;
    public float powerIncrementSpeed;
    public float throwPower;
    public float maxPower;
    public bool spawnedPowerMeter;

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
            StartShake();

            return;
        }

        if (isThrowing)
        {
            StopShake();
            ThrowObj();

            Invoke("DestroyPowerMeter", 1f);
        }
    }

    private void StartShake()
    {
        BoxShake boxShake = playerGrab.grabbedObj.GetComponent<BoxShake>();

        boxShake.StartShakeCoroutine(throwPower, playerGrab);
    }
    private void StopShake()
    {
        BoxShake boxShake = playerGrab.grabbedObj.GetComponent<BoxShake>();

        boxShake.StopShakeCoroutine();
    }

    private void ChargeThrow()
    {
        SpawnPowerMeter();

        if (throwPower < maxPower)
        {
            throwPower += Time.deltaTime * powerIncrementSpeed;
        }
        else if (throwPower >= maxPower)
        {
            throwPower = maxPower;
        }
    }

    private void SpawnPowerMeter()
    {
        if (!spawnedPowerMeter)
        {
            spawnedMeterObj = Instantiate(powerMeterPrefab, transform.position + meterSpawnOffset, Quaternion.identity, transform);
            spawnedMeterObj.GetComponent<PowerMeter>().InitializePlayerThrow(this);
            
            spawnedPowerMeter = true;
        }
    }
    private void DestroyPowerMeter()
    {
        if (spawnedMeterObj)
        {
            Destroy(spawnedMeterObj, destroyDelay);
            
            spawnedPowerMeter = false;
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

        isThrowing = false;
    }

}
