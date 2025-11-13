using System.Linq;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public UIManager uiManager;
    
    AudioSource audioSource;


    public bool isPlatformRotating = false;

    bool isRunning = true;
    public float platformSpeed = 1.5f;

    int score = 0;
    int highScore = 0;

    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;

        audioSource = GetComponent<AudioSource>();
        uiManager.gameOverPanel.SetActive(false);
        isRunning = true;
        Time.timeScale = 1f;

        // GetWalkableList();
        // DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        Debug.Log("play");
        audioSource?.Play();
        if (PlayerPrefs.HasKey("highScore"))
        {
            highScore = PlayerPrefs.GetInt("highScore");
        }

    }


    void FixedUpdate()
    {
        MovePlatform();
    
        if (Input.GetKeyDown(KeyCode.P))
        {
            Debug.Log("P pressed");
            
            SceneManager.LoadScene("PlayStage");
        }
    }

    void MovePlatform()
    {
        if (isRunning)
        {
            GameObject[] normalPlatforms = GameObject.FindGameObjectsWithTag("Platform");
            GameObject[] fixedPlatforms = GameObject.FindGameObjectsWithTag("Fixed Platform");
            GameObject[] platforms = normalPlatforms.Concat(fixedPlatforms).ToArray();

            // platformSpeed += GetSpeedFactor();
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

    float GetSpeedFactor()
    {
        if (score < 5) return 1;
        Debug.Log($"Speed factor: {1 + score * 0.1f}");
        return 1 + score * 0.1f;       
    }

    public void AddScore()
    {
        score += 1;
        platformSpeed += 0.01f;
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
        audioSource.Stop();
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
        CameraStackController.instance.RotationInfoCamera.enabled = false;
        uiManager.ShowGameOverPanel(isHigh);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene("PlayStage");
    }
}
