using System.Collections;
using DG.Tweening;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public static CameraController instance;
    public Camera mainCamera;
    public Canvas uiCanvas;

    void Awake()
    {
        if (!instance)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        mainCamera.transform.position = new Vector3(0, 40, 0);
        uiCanvas.enabled = false;
    }

    void Start()
    {
        StartCoroutine(MoveTitle());
    }

    IEnumerator MoveTitle()
    {
        yield return mainCamera.transform
            .DOMove(Vector3.zero, 2f)
            .SetEase(Ease.OutExpo)
            .WaitForCompletion();

        ToggleInterface(true);
    }
    void ToggleInterface(bool on)
    {
        uiCanvas.enabled = on;
    }


    public IEnumerator MoveCameraBeforeGameStart()
    {
        ToggleInterface(false);
        yield return mainCamera.transform
            .DOMove(new Vector3(0, -60, 0), 2f)
            .SetEase(Ease.InQuad)
            .WaitForCompletion(); 
    } 
}
