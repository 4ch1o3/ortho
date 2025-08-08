using System.Collections;
using UnityEngine;

// 15개 정도 타입의 플랫폼 미리 prefab화 시켜놓고 % 15로 platform type 찾아서 json 연결 등등...
// platform 만들기가 우선
public class PlatformSpawner : MonoBehaviour
{
    public PlatformController controller;
    public Platform platform;
    public Platform fixedPlatform;
    public Platform[] platforms;
    private int pivot = 0;
    public Transform spawnerPos;

    public float spawnNormalInterval = 5f;
    public float spawnFixedInterval = 2.5f;

    Platform lastSpawnedPlatform;

    void Start()
    {
        SpawnInitialPlatform();
    }

    void SpawnInitialPlatform()
    {
        int randomRotationFactor = Mathf.FloorToInt(Random.Range(-1, 2));
        Quaternion rotation = Quaternion.identity * Quaternion.Euler(0, 90 * randomRotationFactor, 0) * Quaternion.Euler(0, 0, 90 * randomRotationFactor);

        lastSpawnedPlatform = Instantiate(platform, spawnerPos.position, rotation);

        controller.platformQueue.Enqueue(lastSpawnedPlatform);
    }

    void Update()
    {
        // if (lastSpawnedPlatform == null) return;

        float movedDist = spawnerPos.position.z - lastSpawnedPlatform.transform.position.z;

        if (lastSpawnedPlatform.isFixed) // NEXT: normal
        {
            if (movedDist >= spawnFixedInterval)
            {
                int randomRotationFactor = Mathf.FloorToInt(Random.Range(-1, 2));
                Quaternion rotation = Quaternion.identity * Quaternion.Euler(0, 90 * randomRotationFactor, 0) * Quaternion.Euler(0, 0, 90 * randomRotationFactor);

                lastSpawnedPlatform = Instantiate(platform, spawnerPos.position, rotation);
                PlatformController.instance.platformQueue.Enqueue(lastSpawnedPlatform);

            }
        }
        else // NEXT: fixed
        {
            if (movedDist >= spawnNormalInterval)
            {
                lastSpawnedPlatform = Instantiate(fixedPlatform, spawnerPos.position, Quaternion.identity);
            }
        }

        foreach (Platform p in controller.platformQueue)
        {
            Debug.Log(p);
            foreach (Walkable w in p.GetComponentsInChildren<Walkable>())
            {
                w.UpdatePoint();
            }
        }
    }
}