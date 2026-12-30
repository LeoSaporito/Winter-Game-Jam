using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private string activeScene;
    [SerializeField] private MusicManager musicManager;
    private void Awake()
    {
        int numberOfLevelManager = FindObjectsByType<LevelManager>(FindObjectsSortMode.None).Length;

        if(numberOfLevelManager > 1) 
        { 
            Destroy(gameObject); 
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        activeScene = SceneManager.GetActiveScene().name;
    }
}
