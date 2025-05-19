using UnityEngine;

public class PlatformController : MonoBehaviour
{
    // List<Platform> platforms;
    Platform currentPlatform;
    PlayerController playerController;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentPlatform = FindFirstObjectByType<Platform>();
        playerController = FindFirstObjectByType<PlayerController>();
        EdgeManager.ReadJson();
    }

    // Update is called once per frame
    void Update()
    {
        playerController.GetCurrentWalkpoint();

        if (!playerController.isMoving) {
            RotateY();
            RotateZ();
        }
    }

    public void RotateY() {
        if (currentPlatform == null) return;
        if (Input.GetKeyDown(KeyCode.W)) {
            currentPlatform.transform.Rotate(0, 90, 0, Space.World);
            playerController.Clear();
        }
        else if (Input.GetKeyDown(KeyCode.S)) {
            currentPlatform.transform.Rotate(0, -90, 0, Space.World);
            playerController.Clear();
        }
        EdgeManager.ReadJson();
    }

    public void RotateZ()
    {
        if (currentPlatform == null) return;
        if (Input.GetKeyDown(KeyCode.A))
        {
            currentPlatform.transform.Rotate(0, 0, 90, Space.World);
            playerController.Clear();
        }
        else if (Input.GetKeyDown(KeyCode.D))
        {
            currentPlatform.transform.Rotate(0, 0, -90, Space.World);
            playerController.Clear();
        }
        EdgeManager.ReadJson();
    }
}
