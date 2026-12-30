using UnityEngine;
using UnityEngine.InputSystem;

public class TransitionCanvas : MonoBehaviour
{
    [SerializeField] private Animator transitionAnimator;
    [SerializeField] private Animator loadingAnimator;

    private void Awake()
    {
        int numberOfMusicManager = FindObjectsByType<MusicManager>(FindObjectsSortMode.None).Length;

        if (numberOfMusicManager > 1)
        {
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }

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
        transitionAnimator.SetTrigger("Loading");
        loadingAnimator.SetTrigger("LittleGuy");
    }
}
