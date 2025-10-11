using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    GameManager gameManager;
    public TMP_Text scoreText;
    public TMP_Text finalScoreText;
    public GameObject gameOverPanel;

    public Button playAgainButton;
    public Button mainTitleButton;

    void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();
        playAgainButton.onClick.AddListener(playAgain);
        mainTitleButton.onClick.AddListener(goToMainTitle);
    }

    public void UpdateScore()
    {
        scoreText.text = "SCORE | " + gameManager.GetScore().ToString();
    }

    public void ShowGameOverPanel()
    {
        finalScoreText.text += gameManager.GetScore().ToString();
        gameOverPanel.SetActive(true);
    }

    void playAgain()
    {
        Debug.Log("clicked");
        gameOverPanel.SetActive(false);
    }

    void goToMainTitle()
    {
        SceneManager.LoadScene("GameTitle");
    }
}