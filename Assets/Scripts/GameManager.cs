using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    
    public bool isPlatformRotating = false;
    public bool isPlayerMoving = false;

    bool isRunning = true;
    public float platformSpeed = 0.2f;

    // singleton gamemanager
    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;

        // GetWalkableList();
        // DontDestroyOnLoad(gameObject);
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
