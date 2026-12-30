using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StageManager : MonoBehaviour
{
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private LevelManager levelManager;

    [Header("Level Completed Data")]
    [SerializeField] private float levelCompleteDelay;
    private Coroutine levelCompletedCoroutine;
    private void Awake()
    {
        playerMovement = FindFirstObjectByType<PlayerMovement>();
        levelManager = FindFirstObjectByType<LevelManager>();
    }
    public void LevelCompleted()
    {
        levelCompletedCoroutine = StartCoroutine(levelCompletedUpdate());
    }
    private IEnumerator levelCompletedUpdate()
    {
        playerMovement.levelCompleted = true;
        yield return new WaitForSeconds(levelCompleteDelay);

        ExitLevel();
        yield return null;
    }
    public void LevelRestart()
    {
        levelManager.LoadingNextScene(SceneManager.GetActiveScene().name);
    }
    public void ExitLevel()
    {
        levelManager.LoadingNextScene("Level Select");
    }
}
