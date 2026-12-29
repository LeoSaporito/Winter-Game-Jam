using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private PlayerGrab playerGrab;
    [SerializeField] private StageManager stageManager;
    private void Awake()
    {
        playerMovement = GetComponent<PlayerMovement>();
        playerGrab = GetComponentInChildren<PlayerGrab>();
        stageManager = FindFirstObjectByType<StageManager>();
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
    public void OnRestart(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            stageManager.LevelRestart();
        }
    }
}
