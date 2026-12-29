using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class PhysicsManager : MonoBehaviour
{
    public PlayerPhysics playerPhysics;
    [SerializeField]private List<PhysicsObject> physicsObjects = new List<PhysicsObject>();

    private void Start()
    {
        playerPhysics = FindFirstObjectByType<PlayerPhysics>();
    }
    void Update()
    {
        playerPhysics.SimulateUpdate();
        foreach (PhysicsObject obj in physicsObjects)
        {
            obj.SimulateUpdate();
        }
    }
    void FixedUpdate()
    {
        playerPhysics.SimulateFixedUpdate();
        foreach(PhysicsObject obj in physicsObjects)
        {
            obj.SimulateFixedUpdate();
        }        
    }
}
