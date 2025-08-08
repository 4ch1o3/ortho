using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public UIManager uiManager;
    
    public bool isPlatformRotating = false;
    public bool isPlayerMoving = false;

    bool isRunning = true;
    public float platformSpeed = 0.2f;

    int score = 0;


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

    public void AddScore()
    {
        score += 1;
        uiManager.UpdateScore();
    }

    public int GetScore()
    {
        return score;
    }

    void EndGame()
    {
        isRunning = false;
        Time.timeScale = 0f;    
    }
}
