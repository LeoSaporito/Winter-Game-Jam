using UnityEngine;

public class FinishingPoint : MonoBehaviour
{
    [SerializeField] private StageManager stageManager;

    private void Awake()
    {
        stageManager = FindFirstObjectByType<StageManager>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            stageManager.LevelCompleted();
        }
    }
}
