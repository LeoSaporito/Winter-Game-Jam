using UnityEngine;

public class LevelManager : MonoBehaviour
{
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
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
