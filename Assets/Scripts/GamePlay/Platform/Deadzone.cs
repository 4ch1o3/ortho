using UnityEngine;

public class Deadzone : MonoBehaviour
{
    bool isTriggered = false;
    void OnTriggerEnter(Collider other)
    {
        if (isTriggered) return;

        if (other.gameObject.CompareTag("PlayerMesh"))
        {
            GameManager.instance.EndGame();
            isTriggered = true;
        }
    }
}
