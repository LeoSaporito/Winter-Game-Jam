using UnityEngine;

public class CameraReference : MonoBehaviour
{
    [SerializeField] private Transform playerTransform;
    [SerializeField] private Transform doorTransform;
    [SerializeField] private float distanceRatio;
    private Vector2 referencePos = Vector2.zero;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        playerTransform = playerObj.GetComponent<Transform>();
    }

    private void Start()
    {
        GameObject exitDoor = GameObject.FindGameObjectWithTag("ExitDoor");
        doorTransform = exitDoor.GetComponent<Transform>();
        referencePos.x = doorTransform.position.x * distanceRatio;
    }

    // Update is called once per frame
    void Update()
    {
        referencePos.x = playerTransform.position.x * distanceRatio;
        transform.position = referencePos;
    }
}
