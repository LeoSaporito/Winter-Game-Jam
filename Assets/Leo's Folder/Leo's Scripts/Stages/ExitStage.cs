using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class ExitStage : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private LevelManager levelManager;
    
    [Header("Data")]
    [SerializeField] private bool isAtExit;
    [SerializeField] private GameObject popUp;
    [SerializeField] private Animator animator;

    private void Start()
    {
        levelManager = FindFirstObjectByType<LevelManager>();
        popUp = GetComponentInChildren<PopUp>().gameObject;        
    }

    private void Update()
    {
        if (isAtExit)
        {
            animator.SetBool("IsInRange", true);
            animator.SetTrigger("PlayAnimation");

            if (Keyboard.current.enterKey.wasPressedThisFrame)
            {
                levelManager.LoadingNextScene("Level Select");
            }
        }
        else
        {
            animator.SetBool("IsInRange", false);
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isAtExit = true;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isAtExit = false;
        }
    }
}
