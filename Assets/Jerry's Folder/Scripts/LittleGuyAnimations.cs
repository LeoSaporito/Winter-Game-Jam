using UnityEngine;
using UnityEngine.SceneManagement;

public class LittleGuyAnimations : MonoBehaviour
{
    [SerializeField] private Animator animator;

    private int npc1Idle;
    private int npc1Wake;
    private int npc2Idle;
    private int npc2Wake;
    private int npc3Idle;
    private int npc3Wake;

    private void Awake()
    {
        npc1Idle = Animator.StringToHash("npc1Idle");
        npc1Wake = Animator.StringToHash("npc1Wake");
        npc2Idle = Animator.StringToHash("npc2Idle");
        npc2Wake = Animator.StringToHash("npc2Wake");
        npc3Idle = Animator.StringToHash("npc3Idle");
        npc3Wake = Animator.StringToHash("npc3Wake");

        animator = GetComponent<Animator>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (SceneManager.GetActiveScene().name == "Level 1")
            animator.CrossFade(npc1Idle, 0, 0);
        if (SceneManager.GetActiveScene().name == "Level 2")
            animator.CrossFade(npc2Idle, 0, 0);
        if (SceneManager.GetActiveScene().name == "Level 3")
            animator.CrossFade(npc3Idle, 0, 0);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlayWakeAnimation()
    {
        if (SceneManager.GetActiveScene().name == "Level 1")
            animator.CrossFade(npc1Wake, 0, 0);
        if (SceneManager.GetActiveScene().name == "Level 2")
            animator.CrossFade(npc2Wake, 0, 0);
        if (SceneManager.GetActiveScene().name == "Level 3")
            animator.CrossFade(npc3Wake, 0, 0);
    }
}
