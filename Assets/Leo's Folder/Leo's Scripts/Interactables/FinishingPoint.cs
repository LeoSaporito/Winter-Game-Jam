using UnityEngine;

public class FinishingPoint : MonoBehaviour
{
    [SerializeField] private LittleGuyAnimations npcAnimations;

    [SerializeField] private StageManager stageManager;

    private void Awake()
    {
        stageManager = FindFirstObjectByType<StageManager>();
        npcAnimations = GetComponent<LittleGuyAnimations>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            stageManager.LevelCompleted();
            npcAnimations.PlayWakeAnimation();
        }
    }
}
