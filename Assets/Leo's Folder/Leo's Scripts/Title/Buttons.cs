using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Buttons : MonoBehaviour
{
    private LevelManager levelManager;
    private void Awake()
    {
        levelManager = FindFirstObjectByType<LevelManager>();
    }
    private void Start()
    {
        GetComponent<Canvas>().sortingOrder = 200;        
    }
    public void StartButtonPressed()
    {
        GetComponent<Canvas>().sortingOrder = 0;
        levelManager.LoadingNextScene("Level Select");
    }
    public void QuitButtonPressed()
    {
        Application.Quit();
    }
}
