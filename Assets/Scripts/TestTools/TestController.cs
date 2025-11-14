#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

public class TestController : MonoBehaviour
{
    public PlayerController player;

    void Start()
    {
        if (!player)
        {
            Debug.LogError("Null Player. Stopping Editor Application");
            #if UNITY_EDITOR
            EditorApplication.isPlaying = false;
            #endif
        }
    }

    void Update()
    {
        Ray cameraRay = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit mouseHit;
        bool bIsRayHit = Physics.Raycast(cameraRay, out mouseHit);

        if (bIsRayHit)
        {
            Vector3 playerOnScreen = Camera.main.WorldToScreenPoint(player.transform.position);

            Debug.DrawLine(playerOnScreen, mouseHit.transform.position);

        }
    }

}