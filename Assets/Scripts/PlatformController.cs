using System.Collections.Generic;
using UnityEngine;

public class PlatformController : MonoBehaviour
{
    // List<Platform> platforms;
    Platform currentPlatform;
    PlayerController playerController;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerController = FindFirstObjectByType<PlayerController>();
    }

    // Update is called once per frame
    void Update()
    {
        playerController.GetCurrentWalkpoint();

        RotateY();
    }

    void RotateY() {
        if (currentPlatform == null) return;
        if (Input.GetKeyDown(KeyCode.W)) {
            currentPlatform.transform.rotation = Quaternion.Euler(90, 0, 0);
        }
        else if (Input.GetKeyDown(KeyCode.S)) {
            currentPlatform.transform.rotation = Quaternion.Euler(-90, 0, 0);
        }
    }
}
