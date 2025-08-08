using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    GameManager gameManager;
    public TMP_Text scoreText;

    void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();
    }

    public void UpdateScore() {
        scoreText.text = "SCORE | " + gameManager.GetScore().ToString();
    }
}