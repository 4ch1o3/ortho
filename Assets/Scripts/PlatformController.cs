using UnityEngine;
using DG.Tweening;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework.Internal;

public class PlatformController : MonoBehaviour
{
    // List<Platform> platforms;
    public static Platform currentPlatform;
    PlayerController playerController;
    Pathfinder pathfinder;
    public SurroundDetector detector;
    bool isRotating = false;

    List<Quaternion> rotations = new List<Quaternion>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentPlatform = FindFirstObjectByType<Platform>();
        playerController = FindFirstObjectByType<PlayerController>();
        // JsonManager.ReadJson();
        pathfinder = FindFirstObjectByType<Pathfinder>();

        isRotating = false;
    }

    // Update is called once per frame
    void Update()
    {
        playerController.GetCurrentWalkpoint();

        if (!playerController.isMoving && !isRotating)
        {
            RotateY();
            RotateZ();
        }

    }

    public void RotationTest()
    {

        if (!rotations.Any(r => Quaternion.Angle(r, currentPlatform.transform.rotation) < 0.1f))
        {
            rotations.Add(currentPlatform.transform.rotation);
        }
        Debug.Log($"total length: {rotations.Count}");
    }


    public void RotateY()
    {
        if (currentPlatform == null) return;

        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.D))
        {
            int multiplier = Input.GetKey(KeyCode.A) ? 1 : -1;
            // currentPlatform.transform.Rotate(0, 90, 0, Space.World);
            isRotating = true;
            GameManager.isPlatformRotating = true;
            currentPlatform.DOComplete();
            currentPlatform.transform.DORotate(new Vector3(0, 90 * multiplier, 0), .3f, RotateMode.WorldAxisAdd)
            .SetEase(Ease.InExpo)
            .OnComplete(() =>
            {
                isRotating = false;
                GameManager.isPlatformRotating = false;

                detector.Reset();
                detector.Detect();
                pathfinder.Clear();
            });
            
            detector.Reset();
            pathfinder.Clear();  
        }
    }

    public void RotateZ()
    {
        if (currentPlatform == null) return;

        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.S))
        {
            int multiplier = Input.GetKey(KeyCode.W) ? 1 : -1;

            isRotating = true;
            GameManager.isPlatformRotating = true;
            currentPlatform.DOComplete();
            currentPlatform.transform.DORotate(new Vector3(0, 0, 90 * multiplier), .3f, RotateMode.WorldAxisAdd)
            .SetEase(Ease.InExpo)
            .OnComplete(() =>
            {
                isRotating = false;
                GameManager.isPlatformRotating = false;

                detector.Reset();
                detector.Detect();
                pathfinder.Clear();
            });

            detector.Reset();
            pathfinder.Clear();

        }
    }
}
