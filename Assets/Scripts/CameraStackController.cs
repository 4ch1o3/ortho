using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;


public class CameraStackController : MonoBehaviour
{
    public static CameraStackController instance;
    public Camera baseCamera;
    public Camera planeCamera;
    public Camera playerCamera;
    List<Camera> cameraStack;
    UniversalAdditionalCameraData cameraData;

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

        cameraData = baseCamera.GetUniversalAdditionalCameraData();
        cameraStack = cameraData.cameraStack;

        foreach (Camera c in cameraStack)
        {
            Debug.Log(c);
        }

    }

    public void RenderPlayerAsTop()
    {
        cameraStack.Remove(playerCamera);
        cameraStack.Add(playerCamera);
    }

    public void RenderPlanesAsTop()
    {
        cameraStack.Remove(planeCamera);
        cameraStack.Add(planeCamera);
    }
}
