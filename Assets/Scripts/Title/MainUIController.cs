using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainUIController : MonoBehaviour
{
    public Button gameStartButton;
    public Button highScoreButton;
    public Button showCreditButton;
    public Button quitButton;

    void Start()
    {
        gameStartButton.onClick.AddListener(() => StartCoroutine(playStart()));
        highScoreButton.onClick.AddListener(showHighScore);
        showCreditButton.onClick.AddListener(showCredit);
        quitButton.onClick.AddListener(quitGame);
    }

    IEnumerator playStart()
    {
        yield return StartCoroutine(CameraController.instance.MoveCameraBeforeGameStart());
        SceneManager.LoadScene("PlayStage");
    }

    void showHighScore()
    {
        // Debug.LogWarning("high score not implemented");
    }

    void showCredit()
    {
        // Debug.LogWarning("credit not implemented");
    }

    void quitGame()
    {
        #if UNITY_STANDALONE
        Application.Quit();
        #endif
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}