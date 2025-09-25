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
            if (currentPlatform.canRotateY && Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.D))
            {
                GameManager.instance.isPlatformRotating = true;
                // Rotate Y axis
                StartCoroutine(RotateY());
            }
            if (currentPlatform.canRotateZ && Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.S))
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

        if (PlayerController.instance.currentCube == null && !PlayerController.instance.isMoving)
        {
            try
            {
                playerCurrentSetter.SelectCurrent(null);
            }
            catch (Exception e)
            {
                EditorApplication.isPaused = true;
                // Debug.Log(e);
            }
        }

        try
        {
            Platform playerDetectedPlatform = PlayerController.instance.currentCube.GetComponentInParent<Platform>();
            if (playerDetectedPlatform == null) return;

            // `playerDetectedPlatform` updates well
            // `playerLandedOnFixed` doesn't updates well
            // DETECTED FIXED AT CURRENT POSITION
            Debug.Log($"playerDetectedPlatform: {playerDetectedPlatform}");

            // if (!playerLandedOnFixed && playerDetectedPlatform.isFixed)
            // {
            //     pastPlatform = platformQueue.Peek();
            //     platformQueue.Dequeue();

            //     currentPlatform = platformQueue.Peek();
            //     Debug.Log($"currentPlatform: {currentPlatform}, currentCube: {player.currentCube}");
            //     applier.ChangeApplyTarget(currentPlatform);
            //     applier.Setup(currentPlatform);
            //     playerLandedOnFixed = true;

            // }
            // // DETECTED NORMAL AT CURRENT POSITION
            // else if (playerLandedOnFixed && !playerDetectedPlatform.isFixed)
            // {
            //     playerLandedOnFixed = false;
            // }
            // else
            // {
            //     return;
            // }

            Debug.Log($"queue front: {platformQueue.Peek()}");
            // TODO: Update ONCE.
            if (playerDetectedPlatform.isFixed)
            // and not updated
            {
                pastPlatform = currentPlatform;
                Debug.Log($"now past: {pastPlatform}");
                platformQueue.Dequeue();

                currentPlatform = platformQueue.Peek();
                Debug.Log($"now current: {currentPlatform}");
            }

        }
        catch (NullReferenceException)
        {

        }
    }

    public void DisablePastPlatform()
    {
        Debug.Log($"disable {pastPlatform}");
        if (pastPlatform == null) return;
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


        if (SceneManager.GetActiveScene() != SceneManager.GetSceneByName("PlayStage")) { isRotating = false; yield break; }
        playerCurrentSetter.SelectCurrent(null);

        applier.ChangeApplyTarget(currentPlatform);
        applier.Setup(currentPlatform);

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


        if (SceneManager.GetActiveScene() != SceneManager.GetSceneByName("PlayStage")) { isRotating = false; yield break; }
        playerCurrentSetter.SelectCurrent(null);

        applier.ChangeApplyTarget(currentPlatform);
        applier.Setup(currentPlatform);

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
