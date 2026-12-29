using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private PlayerThrow playerThrow;
    [SerializeField] private PlayerGrab playerGrab;
    [SerializeField] private StageManager stageManager;
    private void Awake()
    {
        playerMovement = GetComponent<PlayerMovement>();
        playerThrow = GetComponentInChildren<PlayerThrow>();
        playerGrab = GetComponentInChildren<PlayerGrab>();
        stageManager = FindFirstObjectByType<StageManager>();
    }
    public void OnMove(InputAction.CallbackContext context)
    {
        playerMovement.directionalInput = context.ReadValue<Vector2>();
    }
    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            playerMovement.JumpPressed();
        }
    }
    public void OnGrab(InputAction.CallbackContext context)
    {
        if (context.started && playerGrab.CanGrab)
        {
            playerGrab.isGrabbing = !playerGrab.isGrabbing;
        }
/*        if (context.canceled)
        {
            playerGrab.isGrabbing = false;
        }*/
    }
    public void OnRestart(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            stageManager.LevelRestart();
        }
    }
    public void OnThrow(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            playerThrow.throwPower = 0f;
        }

        if (context.performed && playerGrab.isGrabbing)
        {
            playerThrow.isCharging = true;
        }

        if (context.canceled)
        {
            playerThrow.isCharging = false;
            playerThrow.isThrowing = true;
        }
    }
}
