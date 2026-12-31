using UnityEngine;

public class PlayerGrab : MonoBehaviour
{
    [Header("References")]
    public PlayerPhysics playerPhysics;

    [Header("Grab")]
    public bool CanGrab { get; private set; }

    public GameObject detectedObject;

    public GameObject grabbedObj;
    public GameObject grabPosition;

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
        else if(!isGrabbing && grabbedObj)
        {
            Release();
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Interactable") && !isGrabbing)
        {
            CanGrab = true;

            detectedObject = collision.gameObject;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Interactable"))
        {
            detectedObject = null;
            isGrabbing = false;
         
            Release();

            CanGrab = false;
        }
    }
    public void Grab()
    {
        grabbedObj = detectedObject;

        if (grabbedObj.CompareTag("Interactable") && grabbedObj != null)
        {           
            PhysicsObject objPhysicsObject = grabbedObj.GetComponent<PhysicsObject>();
            objPhysicsObject.InitializePlayerGrab(this);

            float moveObjToHandsX = Mathf.MoveTowards(grabPosition.transform.position.x, objPhysicsObject.transform.position.y, objPhysicsObject.deceleration * Time.deltaTime);
            float moveObjToHandsY = Mathf.MoveTowards(objPhysicsObject.transform.position.y, grabPosition.transform.position.y, objPhysicsObject.deceleration * Time.deltaTime);

            objPhysicsObject.transform.position = new Vector3(moveObjToHandsX, moveObjToHandsY, objPhysicsObject.transform.position.z);

            objPhysicsObject.MoveBox(grabbedObj, playerPhysics.velocity);
        }
    }
    public void Release()
    {
        if (!isGrabbing && grabbedObj != null)
        {
            PhysicsObject objPhysicsObject = grabbedObj.GetComponent<PhysicsObject>();
            objPhysicsObject.ReleaseBox();

            isGrabbing = false;
            grabbedObj = null;
        }
    }
}
