using UnityEngine;

public class PlayerGrab : MonoBehaviour
{
    [Header("References")]
    public PlayerMovement playerMovement;

    [Header("Grab")]
    public bool CanGrab { get; private set; }

    public GameObject detectedObject;

    public GameObject grabbedObj;

    public bool isGrabbing;

    private void Start()
    {
        playerMovement = GetComponent<PlayerMovement>();
    }
    private void Update()
    {
        Grabing();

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

            detectedObject = null;
        }
    }
    public void Grabing()
    {
        if (CanGrab || isGrabbing)
        {
            grabbedObj = null;
            return;
        }

        if (CanGrab && isGrabbing)
        {
            grabbedObj = detectedObject;

            playerMovement.MoveBox(grabbedObj);
        }
    }
}
