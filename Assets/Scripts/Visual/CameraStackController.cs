using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;


public class CameraStackController : MonoBehaviour
{
    public static CameraStackController instance;
    public Camera baseCamera;
    public Camera planeCamera;
    public Camera playerCamera;
    public Camera RotationInfoCamera;
    public Camera UICamera;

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

        // always keep rotation info camera on top
        cameraStack.Remove(RotationInfoCamera);
        cameraStack.Add(RotationInfoCamera);
        cameraStack.Remove(UICamera);
        cameraStack.Add(UICamera);
    }

    public void RenderPlayerAsTop()
    {
        playerCamera.enabled = true;
        // Debug.Log("add player camera to top of stack");
        cameraStack.Remove(playerCamera);
        cameraStack.Add(playerCamera);
        // always keep rotation info camera on top
        cameraStack.Remove(RotationInfoCamera);
        cameraStack.Add(RotationInfoCamera);
        cameraStack.Remove(UICamera);
        cameraStack.Add(UICamera);
    }

    public void RenderPlanesAsTop()
    {
        // Debug.Log("add plane camera to top of stack");
        cameraStack.Remove(planeCamera);
        cameraStack.Add(planeCamera);
        // always keep rotation info camera on top
        cameraStack.Remove(RotationInfoCamera);
        cameraStack.Add(RotationInfoCamera);
        cameraStack.Remove(UICamera);
        cameraStack.Add(UICamera);
    }
}
