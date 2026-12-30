using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StageManager : MonoBehaviour
{
    [SerializeField] private PlayerMovement playerMovement;

    [Header("Level Completed Data")]
    [SerializeField] private float levelCompleteDelay;
    private Coroutine levelCompletedCoroutine;
    private void Awake()
    {
        playerMovement = FindFirstObjectByType<PlayerMovement>();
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
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);

        FindFirstObjectByType<MusicManager>().ChangeMusicTrack();
    }
    public void ExitLevel()
    {
        SceneManager.LoadScene("Level Select");

        FindFirstObjectByType<MusicManager>().ChangeMusicTrack();
    }
}
