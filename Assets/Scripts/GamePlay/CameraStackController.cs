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
    }

    // TODO: ignore when player is physically behind
    public void RenderPlayerAsTop()
    {
        playerCamera.enabled = true;
        Debug.Log("add player to top of stack");
        cameraStack.Remove(playerCamera);
        cameraStack.Add(playerCamera);
    }

    public void RenderPlanesAsTop()
    {
        playerCamera.enabled = false;
        Debug.Log("add plane to top of stack");
        cameraStack.Remove(planeCamera);
        cameraStack.Add(planeCamera);
    }
}
