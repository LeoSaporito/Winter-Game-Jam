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

    private void Awake()
    {
        levelManager = FindFirstObjectByType<LevelManager>();
    }
    private void Update()
    {
        if (isAtHut)
        {
            popUp.SetActive(true);

            if (Keyboard.current.enterKey.wasPressedThisFrame)
            {
                SceneManager.LoadScene(levelName);

                FindFirstObjectByType<MusicManager>().ChangeMusicTrack();
            }
        }
        else
        {
            popUp.SetActive(false);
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
