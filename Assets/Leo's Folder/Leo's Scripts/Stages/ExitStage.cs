using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class ExitStage : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private LevelManager levelManager;
    
    [Header("Data")]
    [SerializeField] private bool isAtExit;
    [SerializeField] private GameObject popUp;
   
    private void Start()
    {
        levelManager = FindFirstObjectByType<LevelManager>();
        popUp = GetComponentInChildren<PopUp>().gameObject;        
    }

    private void Update()
    {
        if (isAtExit)
        {
            popUp.SetActive(true);

            if (Keyboard.current.enterKey.wasPressedThisFrame)
            {
                levelManager.LoadingNextScene("Level Select");
            }
        }
        else
        {
            popUp.SetActive(false);
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isAtExit = true;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isAtExit = false;
        }
    }
}
