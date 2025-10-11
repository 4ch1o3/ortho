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
    InfoApplier applier;
    JsonReader jsonReader;

    public Platform[] initialPlatforms;
    public Queue<Platform> platformQueue = new Queue<Platform>();
    Platform pastPlatform;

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
        jsonReader = FindAnyObjectByType<JsonReader>();
        applier = FindAnyObjectByType<InfoApplier>();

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
        if (applier != null)
            applier.Setup(currentPlatform);
    }

    // Update is called once per frame
    void Update()
    {
        UpdateCurrentPlatform();

        if (!isRotating && !GameManager.instance.isPlayerMoving && !currentPlatform.isFixed)
        {
            if (currentPlatform.GetComponent<IllusionStateApplier>().platformData.canRotateY && Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.D))
            {
                GameManager.instance.isPlatformRotating = true;
                // Rotate Y axis
                StartCoroutine(RotateY());
            }
            if (currentPlatform.GetComponent<IllusionStateApplier>().platformData.canRotateZ && Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.S))
            {
                GameManager.instance.isPlatformRotating = true;
                // Rotate Z axis
                StartCoroutine(RotateZ());
            }
        }
    }

    void UpdateCurrentPlatform()
    {
        // Debug.Log($"PlatformController Update(): current: {currentPlatform}");
        if (SceneManager.GetActiveScene() != SceneManager.GetSceneByName("PlayStage")) return;

        if (PlayerController.instance.currentCube == null)
        {
            return;
        }

        Platform playerDetectedPlatform = PlayerController.instance.currentCube.GetComponentInParent<Platform>();
        if (playerDetectedPlatform == null)
        {
            Debug.LogWarning("[PlatformController/UpdateCurrentPlatform] Cannot find parent platform");
        }

        if (playerDetectedPlatform == currentPlatform)
        {
            if (hasPlayerLeftCurrent)
            {
                Debug.Log("Player has returned to current controllable platform");
                hasPlayerLeftCurrent = false;
            }
            return;
        }

        if (playerDetectedPlatform.isFixed && !hasPlayerLeftCurrent)
        {
            hasPlayerLeftCurrent = true;

            if (platformQueue.Count > 0)
            {
                pastPlatform = platformQueue.Dequeue();
                Debug.Log($"[PlatformController/UpdateCurrentPlatform] past platform: {pastPlatform.name}");

                if (platformQueue.Count > 0)
                {
                    currentPlatform = platformQueue.Peek();
                }
                else
                {
                    Debug.Log($"[PlatformController/UpdateCurrentPlatform] No platform left in the queue");
                    currentPlatform = null;
                }
            }
        }

    }

    public void DisablePastPlatform()
    {
        Debug.Log($"disable {pastPlatform}");
        if (pastPlatform == null) return;
        Debug.Log($"[DisablePast] current platform: {currentPlatform}");
        Debug.Log($"player: {player.GetComponentInParent<Walkable>().GetComponentInParent<Platform>()}");
        pastPlatform.gameObject.SetActive(false);
        Destroy(pastPlatform.gameObject);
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

        foreach (var cube in currentPlatform.cubes)
            cube.UpdatePoint();

        if (currentPlatform.GetComponent<IllusionStateApplier>())
        {
            currentPlatform.GetComponent<IllusionStateApplier>().OnRotationFinished();
        }

        if (SceneManager.GetActiveScene() != SceneManager.GetSceneByName("PlayStage")) { isRotating = false; yield break; }
        playerCurrentSetter.SelectCurrent();

        isRotating = false;
        GameManager.instance.isPlatformRotating = false;
        // UpdateAllPlatform();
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

        foreach (var cube in currentPlatform.cubes)
            cube.UpdatePoint();

        if (currentPlatform.GetComponent<IllusionStateApplier>())
        {
            currentPlatform.GetComponent<IllusionStateApplier>().OnRotationFinished();
        }

        if (SceneManager.GetActiveScene() != SceneManager.GetSceneByName("PlayStage")) { isRotating = false; yield break; }
        playerCurrentSetter.SelectCurrent();

        

        isRotating = false;
        GameManager.instance.isPlatformRotating = false;
        // UpdateAllPlatform();
    }

    void UpdateAllPlatform()
    {
        Debug.LogWarning("update called");
        Platform[] allPlatforms = FindObjectsByType<Platform>(FindObjectsSortMode.InstanceID);
        foreach (Platform p in allPlatforms)
        {


            foreach (Walkable w in p.GetComponentsInChildren<Walkable>())
            {
                w.UpdatePoint();
            }
        }
    }
}
