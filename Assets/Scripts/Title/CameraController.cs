using System.Collections;
using DG.Tweening;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Camera mainCamera;
    public Canvas uiCanvas;

    void Awake()
    {
        mainCamera.transform.position = new Vector3(0, 40, 0);
        uiCanvas.enabled = false; // 시작할 때 꺼둔다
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

        ShowInterface();
    }
    void ShowInterface()
    {
        Debug.Log("show");
        uiCanvas.enabled = true;
    }
}
