using System.Collections;
using System.Collections.Generic;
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

    Walkable rightmostCube;

    void Start()
    {
        SpawnInitialPlatform();
        fixedPlatform = Resources.Load<Platform>("Fixed");
        if (fixedPlatform == null)
        {
            // Debug.LogError("fixedplatform not found");
        }
    }

    Platform SelectRandomPlatform()
    {
        // TEST
        // int index = Random.Range(2, 4);
        int index = 5;
        // BUILD
        // int index = Random.Range(0, 6);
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

        lastSpawnedPlatform = Instantiate(platforms[1], spawnerPos.position, rotation);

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
                int yRandomRotationFactor = Mathf.FloorToInt(Random.Range(-1, 4));
                int zRandomRotationFactor = Mathf.FloorToInt(Random.Range(-1, 4));
                while (yRandomRotationFactor == 0 && zRandomRotationFactor == 0)
                {
                    yRandomRotationFactor += Random.Range(-1, 2);
                }

                Platform nextPlatform = SelectRandomPlatform();
                Quaternion rotation;
                switch (nextPlatform.id)
                {
                    case 1: // Y only
                        while (yRandomRotationFactor == 0)
                        {
                            yRandomRotationFactor += Random.Range(-1, 2) % 3;
                        }
                        rotation = Quaternion.Euler(0, 90 * yRandomRotationFactor, 0);
                        break;
                    case 2: // Z only
                        while (zRandomRotationFactor == 0)
                        {
                            zRandomRotationFactor += Random.Range(-1, 4) % 4;
                        }
                        rotation = Quaternion.Euler(0, 0, 90 * zRandomRotationFactor);
                        break;
                    case 4:
                        while (yRandomRotationFactor == 0)
                        {
                            yRandomRotationFactor += Random.Range(-1, 4) % 4;
                        }
                        rotation = Quaternion.Euler(0, 90 * yRandomRotationFactor, 0);
                        break;
                    case 5:
                        List<Quaternion> rotations = new List<Quaternion>() {new Quaternion(0,-0.707106829f,0,0.707106829f), new Quaternion(-0.5f,0.5f,-0.5f,-0.5f), new Quaternion(-0.707106769f,0,-0.707106769f,0), new Quaternion(0.50000006f,0.49999997f,0.49999997f,-0.50000006f)};
                        zRandomRotationFactor = Random.Range(0, 4) % 3;
                        rotation = rotations[zRandomRotationFactor];
                        break;
 
                    default:
                        while (yRandomRotationFactor == 0 && zRandomRotationFactor == 0)
                        {
                            yRandomRotationFactor += Random.Range(-1, 2) % 3;
                        }
                        rotation = Quaternion.identity * Quaternion.Euler(0, 90 * yRandomRotationFactor, 0) * Quaternion.Euler(0, 0, 90 * zRandomRotationFactor);
                        break;
                }

                Debug.Log($"id: {nextPlatform.id} rot: {rotation.eulerAngles}");
                lastSpawnedPlatform = Instantiate(nextPlatform, spawnerPos.position, rotation);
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