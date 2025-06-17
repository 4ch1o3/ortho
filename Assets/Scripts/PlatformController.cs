using UnityEngine;
using DG.Tweening;
using System.Collections.Generic;
using System.Collections;
using UnityEditor.Rendering;
using UnityEngine.UIElements;


public class PlatformController : MonoBehaviour
{
    public static Platform currentPlatform;
    public Detector detector;
    bool isRotating = false;

    List<Quaternion> rotations = new List<Quaternion>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Platform[] platforms = FindObjectsByType<Platform>(FindObjectsSortMode.InstanceID);
        foreach (Platform p in platforms)
        {
            if (p.isFixed) continue;
            else
            {
                currentPlatform = p;
                break;
            } 
        }
        isRotating = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (!isRotating)
        {
            if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.D))
            {
                // Rotate Y axis
                StartCoroutine(RotateY());
                if (!isRotating)
                {
                    foreach (var cube in currentPlatform.cubes)
                        cube.UpdatePoint();
                }
            }
            if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.S))
            {
                // Rotate Z axis
                StartCoroutine(RotateZ());
                if (!isRotating)
                {
                    foreach (var cube in currentPlatform.cubes)
                        cube.UpdatePoint();
                }
            }
        }
    }

    public IEnumerator RotateY()
    {
        if (currentPlatform == null) yield break;
        int multiplier = Input.GetKey(KeyCode.A) ? 1 : -1;
        isRotating = true;

        GameManager.isPlatformRotating = true;
        currentPlatform.DOComplete();
        
        yield return currentPlatform.transform.DORotate(new Vector3(0, 90 * multiplier, 0), .3f, RotateMode.WorldAxisAdd)
            .SetEase(Ease.InExpo)
            .WaitForCompletion();
        yield return null;

        isRotating = false;

        GameManager.isPlatformRotating = false;
        
    }

    public IEnumerator RotateZ()
    {
        if (currentPlatform == null) yield break;
        int multiplier = Input.GetKey(KeyCode.W) ? 1 : -1;
        isRotating = true;

        GameManager.isPlatformRotating = true;
        currentPlatform.DOComplete();

        yield return currentPlatform.transform.DORotate(new Vector3(0, 0, 90 * multiplier), .3f, RotateMode.WorldAxisAdd)
            .SetEase(Ease.InExpo)
            .WaitForCompletion();
        yield return null;

        isRotating = false;

        GameManager.isPlatformRotating = false;
    }

    // public void RotateY()
    // {
    //     if (currentPlatform == null) return;

    //     if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.D))
    //     {
    //         int multiplier = Input.GetKey(KeyCode.A) ? 1 : -1;
    //         // currentPlatform.transform.Rotate(0, 90, 0, Space.World);
    //         isRotating = true;
    //         GameManager.isPlatformRotating = true;
    //         currentPlatform.DOComplete();

    //         currentPlatform.transform.DORotate(new Vector3(0, 90 * multiplier, 0), .3f, RotateMode.WorldAxisAdd)
    //         .SetEase(Ease.InExpo)
    //         .OnComplete(() =>
    //         {
    //             isRotating = false;
    //             GameManager.isPlatformRotating = false;

    //             foreach (var cube in currentPlatform.cubes)
    //             {
    //                 if (cube == null)
    //                 {
    //                     Debug.LogWarning("cube is null in current platform");
    //                     EditorApplication.isPlaying = false;
    //                 }
    //                 cube.UpdatePoint();
    //             }
    //             // detector.Reset();
    //             // detector.Detect();
    //             // pathfinder.Clear();
    //         });

    //         // detector.Reset();
    //         // pathfinder.Clear();  
    //     }
    // }

    // public void RotateZ()
    // {
    //     if (currentPlatform == null) return;

    //     if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.S))
    //     {
    //         int multiplier = Input.GetKey(KeyCode.W) ? 1 : -1;

    //         isRotating = true;
    //         GameManager.isPlatformRotating = true;
    //         currentPlatform.DOComplete();
    //         currentPlatform.transform.DORotate(new Vector3(0, 0, 90 * multiplier), .3f, RotateMode.WorldAxisAdd)
    //         .SetEase(Ease.InExpo)
    //         .OnComplete(() =>
    //         {
    //             isRotating = false;
    //             GameManager.isPlatformRotating = false;

    //             foreach (var cube in currentPlatform.cubes)
    //             {
    //                 cube.UpdatePoint();
    //             }
    //             // detector.Reset();
    //             // detector.Detect();
    //             // pathfinder.Clear();
    //         });

    //         // detector.Reset();
    //         // pathfinder.Clear();

    //     }
    // }
}
