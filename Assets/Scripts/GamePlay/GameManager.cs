using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public UIManager uiManager;
    
    public bool isPlatformRotating = false;
    public bool isPlayerMoving = false;

    bool isRunning = true;
    public float platformSpeed = 1.5f;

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
                p.transform.position += platformSpeed * Time.fixedDeltaTime * -Vector3.forward * GetSpeedFactor();
            }
        }
        else
        {
            return;
        }
    }

    float GetSpeedFactor()
    {
        if (score < 5) return 1;
        return ( 1 + score * 0.1f );       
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

    public void EndGame()
    {
        // call once
        if (!isRunning) return;

        Debug.Log("Game over");
        isRunning = false;
        Time.timeScale = 0f;
        Destroy(PlayerController.instance.gameObject);
        uiManager.ShowGameOverPanel();

    }

    public void RestartGame()
    {
        SceneManager.LoadScene("PlayStage");
    }
}
