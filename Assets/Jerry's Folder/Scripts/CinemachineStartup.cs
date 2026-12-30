using Unity.Cinemachine;
using UnityEngine;

public class CinemachineStartup : MonoBehaviour
{
    CinemachineCamera cam;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = GetComponent<CinemachineCamera>();

        GameObject camRef = GameObject.FindGameObjectWithTag("CameraReference");
        cam.Target.TrackingTarget = camRef.GetComponent<Transform>();
    }

    // Update is called once per frame
    void Update()
    {
    }
}
