using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    GameManager gameManager;
    public TMP_Text scoreText;
    public TMP_Text finalScoreText;
    public TMP_Text highScoreText;
    public GameObject gameOverPanel;
    public GameObject pausePanel;

    public Button playAgainButton;
    public Button continueButton;
    public Button mainTitleButton;
    public Button pauseMainTitleButton;

    void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();
        playAgainButton.onClick.AddListener(playAgain);
        mainTitleButton.onClick.AddListener(goToMainTitle);
        pauseMainTitleButton.onClick.AddListener(goToMainTitle);
        continueButton.onClick.AddListener(continueGame);

        highScoreText.text = "";
    }

    void Update()
    {
        // pause
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (!gameOverPanel.activeSelf && !pausePanel.activeSelf)
            {
                scoreText.gameObject.SetActive(false);
                Time.timeScale = 0f;
                pausePanel.SetActive(true);
            }
        }
    }

    public void UpdateScore()
    {
        scoreText.text = "SCORE | " + gameManager.GetScore().ToString();
    }

    public void ShowGameOverPanel(bool isHighScore)
    {
        AudioSource gameOverSfx = gameOverPanel.GetComponent<AudioSource>();
        finalScoreText.text += gameManager.GetScore().ToString();
        if (isHighScore)
        {
            highScoreText.text = "New high score!";
        }
        else
        {
            if (PlayerPrefs.HasKey("highScore"))
            {
                highScoreText.text = "High score: " + PlayerPrefs.GetInt("highScore").ToString();
            }
        }
        scoreText.gameObject.SetActive(false);
        gameOverPanel.SetActive(true);
        gameOverSfx.Play();
    }

    public void playAgain()
    {
        gameOverPanel.SetActive(false);
        SceneManager.LoadScene("PlayStage");
    }

    public void continueGame() {
        scoreText.gameObject.SetActive(true);
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void goToMainTitle()
    {
        SceneManager.LoadScene("GameTitle");
        gameOverPanel.SetActive(false);
        pausePanel.SetActive(false);
    }
}