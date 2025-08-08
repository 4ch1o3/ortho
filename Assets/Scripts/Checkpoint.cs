using UnityEditor;
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    GameManager gameManager;
    void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();
        if (!gameManager)
        {
            Debug.LogError("Game manager not found.");
            EditorApplication.isPlaying = false;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            gameManager.AddScore();
            Destroy(gameObject);
        }
    }
}
