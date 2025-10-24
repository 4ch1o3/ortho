using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public UIManager uiManager;

    public bool isPlatformRotating = false;

    bool isRunning = true;
    public float platformSpeed = 1.5f;

    int score = 0;
    int highScore = 0;


    // singleton gamemanager
    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;

        uiManager.gameOverPanel.SetActive(false);
        CameraStackController.instance.planeCamera.enabled = false;
        isRunning = true;
        Time.timeScale = 1f;

        // GetWalkableList();
        // DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        if (PlayerPrefs.HasKey("highScore"))
        {
            highScore = PlayerPrefs.GetInt("highScore");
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
        // Destroy(PlayerController.instance.gameObject);

        bool isHigh = highScore < score;
        if (isHigh)
        {
            PlayerPrefs.SetInt("highScore", score);
        }
        // disable all overlay cameras and then show panel
        CameraStackController.instance.planeCamera.enabled = false;
        CameraStackController.instance.playerCamera.enabled = false;
        uiManager.ShowGameOverPanel(isHigh);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene("PlayStage");
    }
}
