using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class LevelData : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private LevelManager levelManager;

    [Header("Data")]
    [SerializeField] private string levelName;
    [SerializeField] private GameObject popUp;
    [SerializeField] private bool isAtHut;
    [SerializeField] private Animator animator;

    private void Awake()
    {
        levelManager = FindFirstObjectByType<LevelManager>();
        animator = GetComponentInChildren<Animator>();
    }
    private void Update()
    {
        if (isAtHut)
        {
            animator.SetBool("IsInRange", true);
            animator.SetTrigger("PlayAnimation");

            if (Keyboard.current.enterKey.wasPressedThisFrame)
            {
                levelManager.LoadingNextScene(levelName);                
            }
        }
        else
        {
            animator.SetBool("IsInRange", false);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isAtHut = true;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isAtHut = false;
        }
    }
}
