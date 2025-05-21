using UnityEngine;
using DG.Tweening;

public class PlatformController : MonoBehaviour
{
    // List<Platform> platforms;
    Platform currentPlatform;
    PlayerController playerController;
    bool isRotating = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentPlatform = FindFirstObjectByType<Platform>();
        playerController = FindFirstObjectByType<PlayerController>();
        EdgeManager.ReadJson();
        isRotating = false;
    }

    // Update is called once per frame
    void Update()
    {
        playerController.GetCurrentWalkpoint();

        if (!playerController.isMoving && !isRotating) {
            RotateY();
            RotateZ();
        }
    }

    public void RotateY() {
        if (currentPlatform == null) return;

        
        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.D))
        {
            int multiplier = Input.GetKey(KeyCode.A) ? 1 : -1;
            // currentPlatform.transform.Rotate(0, 90, 0, Space.World);
            isRotating = true;
            currentPlatform.DOComplete();
            currentPlatform.transform.DORotate(new Vector3(0, 90 * multiplier, 0), .3f, RotateMode.WorldAxisAdd)
            .SetEase(Ease.InExpo)
            .OnComplete(() => { isRotating = false; });
            playerController.Clear();
        }
        
        EdgeManager.ReadJson();
    }

    public void RotateZ()
    {
        if (currentPlatform == null) return;

        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.S))
        {
            int multiplier = Input.GetKey(KeyCode.W) ? 1 : -1;

            isRotating = true;
            currentPlatform.DOComplete();
            currentPlatform.transform.DORotate(new Vector3(0, 0, 90 * multiplier), .3f, RotateMode.WorldAxisAdd)
            .SetEase(Ease.InExpo)
            .OnComplete(() => { isRotating = false; });
            playerController.Clear();
        }
        EdgeManager.ReadJson();
    }
}
