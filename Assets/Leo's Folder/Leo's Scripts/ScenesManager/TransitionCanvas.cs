using UnityEngine;
using UnityEngine.InputSystem;

public class TransitionCanvas : MonoBehaviour
{
    [SerializeField] private Animator transitionAnimator;
    [SerializeField] private Animator loadingAnimator;

    private void Awake()
    {
        transitionAnimator = GetComponent<Animator>();
    }
    private void Update()
    {
        if (Keyboard.current.hKey.wasPressedThisFrame)
        {
            PlayTransition();
        }
    }
    public void PlayTransition()
    {
        transitionAnimator.SetTrigger("LittleGuy");
        loadingAnimator.SetTrigger("Loading");
    }
}
