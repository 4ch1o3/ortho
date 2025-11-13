 

using UnityEditor;
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    GameManager gameManager;
    AudioSource effectSound;
    bool isTriggerEntered = false;
    bool isTriggerExited = false;
    void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();
        effectSound = GetComponent<AudioSource>();
        if (!gameManager)
        {
            // Debug.LogError("Game manager not found.");
            EditorApplication.isPlaying = false;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        // prevent calling twice
        if (isTriggerEntered) return;

        if (other.gameObject.GetComponentInParent<PlayerController>())
        {
            isTriggerEntered = true;
            Debug.Log($"[Checkpoint] Trigger Enter");
            PlayerController player = other.gameObject.GetComponentInParent<PlayerController>();
            StartCoroutine(player.mover.StartJumpingToNext());
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (isTriggerExited) return;

        if (other.gameObject.GetComponentInParent<PlayerController>())
        {
            isTriggerExited = true;
            Debug.Log($"[Checkpoint] Trigger Enter");
            PlayerController player = other.gameObject.GetComponentInParent<PlayerController>();
            StartCoroutine(player.mover.FinishJumpingToNext());
            GameManager.instance.AddScore();
        }
    }
}
