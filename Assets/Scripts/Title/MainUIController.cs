using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class MainUIController : MonoBehaviour
{
    public Button gameStartButton;
    public Button highScoreButton;
    public Button showCreditButton;
    public Button quitButton;

    public TMP_Text panelTitle;
    public TMP_Text panelContent;
    public GameObject panel;
    public Button panelCloseButton;
    public Image buttonLayout;

    AudioSource clickSfx;

    void Start()
    {
        clickSfx = GetComponent<AudioSource>();

        gameStartButton.onClick.AddListener(() => StartCoroutine(playStart()));
        highScoreButton.onClick.AddListener(showHighScore);
        showCreditButton.onClick.AddListener(showCredit);
        quitButton.onClick.AddListener(quitGame);
        panelCloseButton.onClick.AddListener(closePanel);
        panel.SetActive(false);
    }

    IEnumerator playStart()
    {
        PlayClickSound();
        yield return StartCoroutine(CameraController.instance.MoveCameraBeforeGameStart());
        SceneManager.LoadScene("PlayStage");
    }

    public void closePanel()
    {
        PlayClickSound();
        panel.SetActive(false);
        toggleButtons(true);
    }

    void showHighScore()
    {
        panelTitle.text = "HIGH SCORE";
        if (PlayerPrefs.HasKey("highScore"))
        {
            panelContent.text = "High Score: " + PlayerPrefs.GetInt("highScore");
        }
        else
        {
            panelContent.text = "No record. Get your first high score!";
        }

        PlayClickSound();
        toggleButtons(false);
        panel.SetActive(true);
    }

    void showCredit()
    {
        toggleButtons(false);
        panelTitle.text = "CREDIT";
        panelContent.text = "Designed & Developed by po7ato\n\nMusic: \"Galactic Whisper\" created with SUNO AI";

        PlayClickSound();
        panel.SetActive(true);
    }

    void toggleButtons(bool enable)
    {
        buttonLayout.gameObject.SetActive(enable);
    }
    
    void PlayClickSound()
    {
        clickSfx.Play();
    }

    void quitGame()
    {
        PlayClickSound();
        #if UNITY_STANDALONE
        Application.Quit();
        #endif
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}