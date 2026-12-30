using UnityEngine;

public class SFXObjectStartup : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Start()
    {
        audioSource.pitch = Random.Range(0.9f, 1.1f);
    }
}
