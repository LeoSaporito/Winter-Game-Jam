using System;
using UnityEngine;

public class PlayerThrow : MonoBehaviour
{
    [SerializeField] private PlayerGrab playerGrab;

    public bool isThrown;

    public float powerIncrementSpeed;
    public float throwPower;
    public float maxPower;

    private void Awake()
    {
        playerGrab = GetComponent<PlayerGrab>();
    }

    private void Update()
    {
        if (isThrown)
        {
            ThrowObj();
        }
        else
        {
            throwPower = 0f;
        }
    }

    private void ThrowObj()
    {
        while (throwPower < maxPower)
        {
            throwPower += Time.deltaTime * powerIncrementSpeed;
        }
    }
}
