using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    GameManager gameManager;
    public TMP_Text scoreText;
    public TMP_Text finalScoreText;
    public TMP_Text highScoreText;
    public GameObject gameOverPanel;

    public Button playAgainButton;
    public Button mainTitleButton;

    void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();
        playAgainButton.onClick.AddListener(playAgain);
        mainTitleButton.onClick.AddListener(goToMainTitle);

        highScoreText.text = "";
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
        gameOverPanel.SetActive(true);
        gameOverSfx.Play();
    }

    public void playAgain()
    {
        gameOverPanel.SetActive(false);
        SceneManager.LoadScene("PlayStage");
    }

    public void goToMainTitle()
    {
        SceneManager.LoadScene("GameTitle");
        gameOverPanel.SetActive(false);
    }
}