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

    private void Awake()
    {
        playerPhysics = GetComponentInParent<PlayerPhysics>();
    }

    private void Update()
    {
        Grab();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ground") || collision.CompareTag("Interactable"))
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
/*        if (!CanGrab || !isGrabbing)
        {
            Release();
            return;
        }
*/
        
        if (CanGrab && isGrabbing)
        {
            grabbedObj = detectedObject;

            PhysicsObject objPhysicsObject = grabbedObj.GetComponent<PhysicsObject>();

            float moveObjToHands = Mathf.MoveTowards(objPhysicsObject.transform.position.y, transform.position.y + 0.5f, objPhysicsObject.deceleration * Time.deltaTime);

            objPhysicsObject.transform.position = new Vector3(objPhysicsObject.transform.position.x, moveObjToHands, objPhysicsObject.transform.position.z);
                
            objPhysicsObject.MoveBox(grabbedObj, playerPhysics.velocity);
        }
    }
    public void Release()
    {
        if (grabbedObj != null)
        {
            PhysicsObject objPhysicsObject = grabbedObj.GetComponent<PhysicsObject>();
            objPhysicsObject.ReleaseBox();
            
            isGrabbing = false;

            grabbedObj = null;
        }
    }
}
