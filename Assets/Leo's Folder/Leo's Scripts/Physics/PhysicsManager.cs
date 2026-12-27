using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class PhysicsManager : MonoBehaviour
{
    [SerializeField]private List<PhysicsObject> physicsObjects = new List<PhysicsObject>();
    
    void Update()
    {
        foreach(PhysicsObject obj in physicsObjects)
        {
            obj.SimulateUpdate();
        }
    }
    void FixedUpdate()
    {
        foreach(PhysicsObject obj in physicsObjects)
        {
            obj.SimulateFixedUpdate();
        }        
    }
}
