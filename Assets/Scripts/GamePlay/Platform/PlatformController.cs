using UnityEngine;
using DG.Tweening;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.SceneManagement;
using System;
using UnityEditor;

public class PlatformController : MonoBehaviour
{
    public static PlatformController instance;
    public Platform currentPlatform;
    public Detector detector;
    public PlayerController player;
    CurrentSetter playerCurrentSetter;
    public Platform[] initialPlatforms;
    public Queue<Platform> platformQueue = new Queue<Platform>();
    Platform pastPlatform;
    Platform pastFixedPlatform;
    RotationInfoUI infoPlane;

    bool isRotating = false;
    public bool playerLandedOnFixed = false;
    private bool hasPlayerLeftCurrent = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (gameObject != null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }


        playerCurrentSetter = FindAnyObjectByType<CurrentSetter>();

        initialPlatforms = FindObjectsByType<Platform>(FindObjectsSortMode.InstanceID);
        foreach (Platform p in initialPlatforms)
        {
            if (p.isFixed) continue;
            else
            {
                platformQueue.Enqueue(p);
            }
        }
        currentPlatform = platformQueue.Peek();
        isRotating = false;
    }

    void Start()
    {
        if (currentPlatform.GetComponentInChildren<RotationInfoUI>() != null)
        {
            infoPlane = currentPlatform.GetComponentInChildren<RotationInfoUI>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        UpdateCurrentPlatform();

        if (!isRotating && !player.isMoving && !currentPlatform.isFixed)
        {
            if (currentPlatform.GetComponent<IllusionStateApplier>().platformData.canRotateY && (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.D)))
            {
                if (infoPlane != null)
                {
                    infoPlane.gameObject.SetActive(false);
                }
                GameManager.instance.isPlatformRotating = true;
                // Rotate Y axis
                StartCoroutine(RotateY());
            }
            if (currentPlatform.GetComponent<IllusionStateApplier>().platformData.canRotateZ && (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.S)))
            {
                if (infoPlane != null)
                {
                    infoPlane.gameObject.SetActive(false);
                }
                GameManager.instance.isPlatformRotating = true;
                // Rotate Z axis
                StartCoroutine(RotateZ());
            }
        }
        {
            
        }
    }

    void UpdateCurrentPlatform()
    {
        // Debug.Log($"[UpdateCurrentPlatform] Update(): current: {currentPlatform}");
        if (SceneManager.GetActiveScene() != SceneManager.GetSceneByName("PlayStage")) return;

        if (PlayerController.instance.currentCube == null)
        {
            return;
        }

        Platform playerDetectedPlatform = PlayerController.instance.currentCube.transform.parent.gameObject.GetComponent<Platform>();
        
        // GUARD
        if (playerDetectedPlatform == null)
        {
            Debug.LogWarning("[PlatformController/UpdateCurrentPlatform] Cannot find parent platform");
        }

        // when player arrive at next platform; coming back to normal platform
        if (playerDetectedPlatform == currentPlatform)
        {
            if (hasPlayerLeftCurrent)
            {
                Debug.Log("Player has returned to current controllable platform");
                hasPlayerLeftCurrent = false;
                // already called when finishing jumping. consider removing line below
                playerCurrentSetter.SelectCurrent();

                DropPastPlatform(pastFixedPlatform);
                DropPastPlatform();
                pastFixedPlatform = null;
            }
            return;
        }

        if (playerDetectedPlatform.isFixed && !hasPlayerLeftCurrent)
        {
            hasPlayerLeftCurrent = true;

            if (platformQueue.Count > 0)
            {
                pastPlatform = platformQueue.Dequeue();
                // disconnect with platform
                player.transform.parent = null;
                Debug.Log($"[PlatformController/UpdateCurrentPlatform] past platform: {pastPlatform.name}");
                pastFixedPlatform = playerDetectedPlatform;

                if (platformQueue.Count > 0)
                {
                    currentPlatform = platformQueue.Peek();
                    if (currentPlatform.GetComponent<IllusionStateApplier>())
                    {
                        currentPlatform.GetComponent<IllusionStateApplier>().OnRotationFinished();
                    }
                    
                    if (currentPlatform.GetComponentInChildren<RotationInfoUI>() != null)
                    {
                        infoPlane = currentPlatform.GetComponentInChildren<RotationInfoUI>();
                    } 
                }
                else
                {
                    Debug.Log($"[PlatformController/UpdateCurrentPlatform] No platform left in the queue");
                    currentPlatform = null;
                }
            }
        }

    }

    // return cube and local axis defined on current platform's platform data
    public (Walkable, Vector3) GetStartingPoint()
    {
        if (currentPlatform == null)
        {
            throw new NullReferenceException("[PlatformController] Cannot access starting point. Currentplatform is null");
        }

        PlatformData data = currentPlatform.GetComponent<IllusionStateApplier>().platformData;

        return (data.startCube, data.startLocalAxis);

    }

    public bool isPastPlatformAlive()
    {
        return pastPlatform != null;
    }

    /// <summary>
    /// Drop specific platform. Use for fixed platforms.
    /// </summary>
    /// <param name="platform"></param>
    void DropPastPlatform(Platform platform)
    {
        if (platform != null)
        {
            platform.transform.DOMoveY(-27f, 0.7f).SetEase(Ease.InSine).WaitForCompletion();
        }
    }

    /// <summary>
    /// Drop empty past normal platform.
    /// </summary>
    public void DropPastPlatform()
    {
        Debug.Log($"disable {pastPlatform}");
        if (pastPlatform == null) return;

        Debug.Log($"[DisablePast] current platform: {currentPlatform}");

        foreach (var plane in pastPlatform.illusionPlane)
        {
            plane.SetActive(false);
        }

        pastPlatform.transform.DOMoveY(-27f, 0.7f).SetEase(Ease.InSine).WaitForCompletion();
        pastPlatform = null;
    }
    

    public IEnumerator RotateY()
    {
        if (currentPlatform == null) yield break;
        int multiplier = Input.GetKey(KeyCode.A) ? 1 : -1;
        isRotating = true;


        currentPlatform.DOComplete();
        currentPlatform.PlayTurnSound();

        yield return currentPlatform.transform.DORotate(new Vector3(0, 90 * multiplier, 0), .3f, RotateMode.WorldAxisAdd)
            .SetEase(Ease.InExpo)
            .WaitForCompletion();


        yield return new WaitForSeconds(0.05f);

        foreach (var cube in currentPlatform.cubes)
            cube.UpdatePoint();

        if (currentPlatform.GetComponent<IllusionStateApplier>())
        {
            currentPlatform.GetComponent<IllusionStateApplier>().OnRotationFinished();
        }

        // if (SceneManager.GetActiveScene() != SceneManager.GetSceneByName("PlayStage")) { isRotating = false; yield break; }
        playerCurrentSetter.SelectCurrent();

        isRotating = false;
        Debug.Log($"should be false: {isRotating}");
        GameManager.instance.isPlatformRotating = false;
        // UpdateAllPlatform();
    }

    public IEnumerator RotateZ()
    {
        if (currentPlatform == null) yield break;
        int multiplier = Input.GetKey(KeyCode.W) ? 1 : -1;
        isRotating = true;

        currentPlatform.DOComplete();
        currentPlatform.PlayTurnSound();

        yield return currentPlatform.transform.DORotate(new Vector3(0, 0, 90 * multiplier), .3f, RotateMode.WorldAxisAdd)
            .SetEase(Ease.InExpo)
            .WaitForCompletion();


        yield return new WaitForSeconds(0.05f);

        foreach (var cube in currentPlatform.cubes)
            cube.UpdatePoint();

        if (currentPlatform.GetComponent<IllusionStateApplier>())
        {
            currentPlatform.GetComponent<IllusionStateApplier>().OnRotationFinished();
        }

        // if (SceneManager.GetActiveScene() != SceneManager.GetSceneByName("PlayStage")) { isRotating = false; yield break; }
        playerCurrentSetter.SelectCurrent();

        isRotating = false;
        Debug.Log($"should be false, {isRotating}");
        GameManager.instance.isPlatformRotating = false;
    }

    #if UNITY_EDITOR
    void OnDrawGizmos()
    {
        if (EditorApplication.isPlaying)
        {
            if (currentPlatform)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireCube(currentPlatform.transform.position, new Vector3(10, 10, 10));
            }
        }
    }
    #endif
}
