 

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
        if (isTriggerEntered) return;
        isTriggerEntered = true;

        if (other.CompareTag("PlayerMesh"))
        {
            PlayerController player = other.transform.parent.gameObject.GetComponent<PlayerController>();
            if (player)
            {
                // shouldn't be false
                if (!player.mover.ForceQuitMoving())
                {
                    Debug.LogError("[TriggerEnter] force quiiting failed");
                    EditorApplication.isPaused = true;
                }
                
                player.isMoving = true;
                PlatformController.instance.ForceUpdatePlatform();
                Debug.Log($"[Checkpoint] current Platform: {PlatformController.instance.currentPlatform}");
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (isTriggerExited) return;
        isTriggerExited = true;

        if (other.CompareTag("PlayerMesh"))
        {
            PlayerController player = other.transform.parent.gameObject.GetComponent<PlayerController>();
            if (player)
            {
                // Debug.LogWarning("[Trigger] player trigger enter");
                gameManager.AddScore();

                // Debug.Log($"[Checkpoint/OnTrigger] {other.transform.parent.gameObject}");

                // this line is equal to `this.StartCoroutine();`
                effectSound.Play();
                StartCoroutine(PlayerController.instance.mover.JumpToNextPlatform());
            }
        }
        // Destroy(gameObject);
    }
}
