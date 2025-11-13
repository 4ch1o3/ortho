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

    void OnGUI()
    {
        GUI.Box(new Rect(0, 0, 200, 40), "deadzone triggered");
    }
}
