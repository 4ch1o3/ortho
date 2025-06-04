using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private static GameManager instance;
    // public List<WalkableModel> edges = new List<WalkableModel>();
    public List<Walkable> cubes = new List<Walkable>();

    public static bool isPlatformRotating = false;
    public static bool isPlayerMoving = false;

    bool isRunning = true;
    public float platformSpeed = 0.2f;
    float dist = 0;

    // singleton gamemanager
    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;

        GetWalkableList();
        // DontDestroyOnLoad(gameObject);
    }

    void GetWalkableList()
    {
        GameObject currentPlatform = GameObject.FindGameObjectsWithTag("Platform")[0];

        Walkable[] children = currentPlatform.GetComponentsInChildren<Walkable>();
        foreach (Walkable cube in children)
        {
            cubes.Add(cube);
        }
    }

    void FixedUpdate()
    {
        MovePlatform();
    }

    void MovePlatform()
    {
        if (isRunning)
        {
            GameObject[] platforms = GameObject.FindGameObjectsWithTag("Platform");
            foreach (GameObject p in platforms)
            {
                p.transform.position += platformSpeed * Time.fixedDeltaTime * -Vector3.forward;
            }
        }
        else
        {
            return;
        }
    }

    void EndGame()
    {
        isRunning = false;
        Time.timeScale = 0f;    
    }
}
