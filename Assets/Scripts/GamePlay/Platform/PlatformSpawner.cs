using System.Collections;
using UnityEditor;
using UnityEngine;

public class PlatformSpawner : MonoBehaviour
{
    public PlatformController controller;
    // public Platform platform;
    private Platform fixedPlatform;
    public Platform[] platforms;
    public Transform spawnerPos;

    public float spawnFixedInterval = 2.5f;

    Platform lastSpawnedPlatform;


    void Start()
    {
        SpawnInitialPlatform();
        fixedPlatform = Resources.Load<Platform>("Fixed");
        if (fixedPlatform == null)
        {
            // Debug.LogError("fixedplatform not found");
            EditorApplication.isPlaying = false;
        }
    }

    Platform SelectRandomPlatform()
    {
        // TEST
        int index = Random.Range(0, 2);
        // BUILD
        // int index = Random.Range(0, 4);
        return platforms[index];
    }
    
    void SpawnInitialPlatform()
    {
        int randomRotationFactor = Random.Range(-1, 2);
        while (randomRotationFactor == 0)
        {
            randomRotationFactor += Random.Range(-1, 2);
        }

        Quaternion rotation = Quaternion.identity * Quaternion.Euler(0, 90 * randomRotationFactor, 0) * Quaternion.Euler(0, 0, 90 * randomRotationFactor);

        lastSpawnedPlatform = Instantiate(SelectRandomPlatform(), spawnerPos.position, rotation);

        controller.platformQueue.Enqueue(lastSpawnedPlatform);
    }

    void Update()
    {
        // if (lastSpawnedPlatform == null) return;

        float movedDist = spawnerPos.position.z - lastSpawnedPlatform.transform.position.z;

        if (lastSpawnedPlatform.isFixed) // NEXT: normal
        {
            float interval = 9f;
            if (movedDist >= interval)
            {
                int randomRotationFactor = Mathf.FloorToInt(Random.Range(-1, 2));
                Quaternion rotation = Quaternion.identity * Quaternion.Euler(0, 90 * randomRotationFactor, 0) * Quaternion.Euler(0, 0, 90 * randomRotationFactor);

                lastSpawnedPlatform = Instantiate(SelectRandomPlatform(), spawnerPos.position, rotation);
                PlatformController.instance.platformQueue.Enqueue(lastSpawnedPlatform);

            }
        }
        else // NEXT: fixed
        {
            float interval = spawnFixedInterval;
            if (movedDist >= interval)
            {
                lastSpawnedPlatform = Instantiate(fixedPlatform, spawnerPos.position, Quaternion.identity);
            }
        }

        foreach (Platform p in controller.platformQueue)
        {
            foreach (Walkable w in p.GetComponentsInChildren<Walkable>())
            {
                // w.UpdatePoint();
            }
        }
    }

    float GetLastPlatformSize(Platform lastSpawnedPlatform)
    {
        if (lastSpawnedPlatform.isFixed) return 5f;

        Vector3 lastBoundSize = lastSpawnedPlatform.bounds.size;

        return Mathf.RoundToInt(Mathf.Max(lastBoundSize.x, lastBoundSize.y, lastBoundSize.z));
    }
}