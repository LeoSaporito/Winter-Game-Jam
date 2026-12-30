using System.Collections;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private string activeScene;
    

    private Coroutine nextLevelCoroutine;
    [SerializeField] private float delay;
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
    void Start()
    {
        activeScene = SceneManager.GetActiveScene().name;
    }

    public void LoadingNextScene(string sceneName)
    {        
        if (nextLevelCoroutine == null)
        {
            nextLevelCoroutine = StartCoroutine(NextLevelUpdate(sceneName));
        }
        else
        {
            StopCoroutine(nextLevelCoroutine);
        }
    }    
    private IEnumerator NextLevelUpdate(string sceneName)
    {
        FindFirstObjectByType<TransitionCanvas>().PlayTransition();
        FindFirstObjectByType<MusicManager>().ChangeMusicTrack();
        
        yield return new WaitForSeconds(delay);

        nextLevelCoroutine = null;
        SceneManager.LoadScene(sceneName);

        yield return null;
    }
}
