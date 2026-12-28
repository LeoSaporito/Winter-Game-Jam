using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private PlayerGrab playerGrab;
    private void Awake()
    {
        playerMovement = GetComponent<PlayerMovement>();
    }
    public void OnMove(InputAction.CallbackContext context)
    {
        playerMovement.directionalInput = context.ReadValue<Vector2>();
    }
    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            playerMovement.JumpPressed();
        }
    }
    public void OnGrab(InputAction.CallbackContext context)
    {
        if (context.performed && playerGrab.CanGrab)
        {
            playerGrab.isGrabbing = true;
        }
        if (context.canceled)
        {
            playerGrab.isGrabbing = false;
        }
    }
}
