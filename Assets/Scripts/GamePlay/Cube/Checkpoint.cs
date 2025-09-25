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
            // Debug.LogError("Game manager not found.");
            EditorApplication.isPlaying = false;
        }
    }

    void OnTriggerExit(Collider other)
    {
        Debug.Log("trigger exit");
        if (other.tag == "Player")
        {
            gameManager.AddScore();
            Debug.Log("Want to destroy platform now");
            // Destroy(gameObject);

            PlayerController player = other.transform.GetComponent<PlayerController>();
            if (player)
            {
                player.currentCube.GetComponentInParent<Platform>();
                
            }
        }


        // Destroy past platform, but check if player's current had been updated

    }
}
