using UnityEngine;
using DG.Tweening;
using System.Collections.Generic;
using System.Collections;
using UnityEditor;


public class PlatformController : MonoBehaviour
{
    public static Platform currentPlatform;
    public Detector detector;
    CurrentSetter playerCurrentSetter;
    InfoApplier applier;
    bool isRotating = false;

    List<Quaternion> rotations = new List<Quaternion>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerCurrentSetter = FindAnyObjectByType<CurrentSetter>();
        applier = FindAnyObjectByType<InfoApplier>();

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
                GameManager.instance.isPlatformRotating = true;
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
                GameManager.instance.isPlatformRotating = true;
                // Rotate Z axis
                StartCoroutine(RotateZ());

                if (!isRotating)
                {
                    foreach (var cube in currentPlatform.cubes)
                        cube.UpdatePoint();
                    // TODO: apply json on walkpoints
                }
            }
        }
    }

    public IEnumerator RotateY()
    {
        if (currentPlatform == null) yield break;
        int multiplier = Input.GetKey(KeyCode.A) ? 1 : -1;
        isRotating = true;


        currentPlatform.DOComplete();

        yield return currentPlatform.transform.DORotate(new Vector3(0, 90 * multiplier, 0), .3f, RotateMode.WorldAxisAdd)
            .SetEase(Ease.InExpo)
            .WaitForCompletion();

        
        yield return new WaitForSeconds(0.05f);
                // Debug.Log(currentPlatform.transform.rotation);
        playerCurrentSetter.SelectCurrent(null);
        applier.Setup();

        isRotating = false;
        GameManager.instance.isPlatformRotating = false;

    }

    public IEnumerator RotateZ()
    {
        if (currentPlatform == null) yield break;
        int multiplier = Input.GetKey(KeyCode.W) ? 1 : -1;
        isRotating = true;

        currentPlatform.DOComplete();

        yield return currentPlatform.transform.DORotate(new Vector3(0, 0, 90 * multiplier), .3f, RotateMode.WorldAxisAdd)
            .SetEase(Ease.InExpo)
            .WaitForCompletion();


        yield return new WaitForSeconds(0.05f);
                // Debug.Log(currentPlatform.transform.rotation);
        playerCurrentSetter.SelectCurrent(null);
        applier.Setup();

        isRotating = false;
        GameManager.instance.isPlatformRotating = false;
        
    }
}
