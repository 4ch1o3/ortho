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
            Destroy(gameObject);

            PlayerController player = other.transform.GetComponent<PlayerController>();
            if (player)
            {
                Debug.Log($"[Checkpoint] player platform: {player.currentCube.GetComponentInParent<Platform>()}");
                player.animator.SetBool("isLeaving", true);
            }
            PlatformController.instance.DisablePastPlatform();
        }
    }
}
