using UnityEngine;

public class PlayerGrab : MonoBehaviour
{
    [Header("References")]
    public PlayerPhysics playerPhysics;

    [Header("Grab")]
    public bool CanGrab { get; private set; }

    public GameObject detectedObject;

    public GameObject grabbedObj;

    public bool isGrabbing;

    public float pickupHeight = 0.5f;

    private void Awake()
    {
        playerPhysics = GetComponentInParent<PlayerPhysics>();
    }

    private void Update()
    {
        if (isGrabbing)
        {
            Grab();
        }
        else
        {
            Release();
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ground") || collision.CompareTag("Interactable") && !isGrabbing)
        {
            CanGrab = true;

            detectedObject = collision.gameObject;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject == detectedObject)
        {
            CanGrab = false;

            Release();
        }
    }
    public void Grab()
    {
        grabbedObj = detectedObject;

        grabbedObj.transform.SetParent(transform); // <<-- Temp Fix

        PhysicsObject objPhysicsObject = grabbedObj.GetComponent<PhysicsObject>();

        float moveObjToHands = Mathf.MoveTowards(objPhysicsObject.transform.position.y, transform.position.y + pickupHeight, objPhysicsObject.deceleration * Time.deltaTime);

        objPhysicsObject.transform.position = new Vector3(objPhysicsObject.transform.position.x, moveObjToHands, objPhysicsObject.transform.position.z);
                
        objPhysicsObject.MoveBox(grabbedObj, playerPhysics.velocity);
    }
    public void Release()
    {
        if (grabbedObj != null)
        {
            PhysicsObject objPhysicsObject = grabbedObj.GetComponent<PhysicsObject>();
            objPhysicsObject.ReleaseBox();

            grabbedObj.transform.SetParent(null); // <<-- Temp Fix

            isGrabbing = false;
            grabbedObj = null;
        }
    }
}
