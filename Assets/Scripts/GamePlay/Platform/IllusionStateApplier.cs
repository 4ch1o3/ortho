using UnityEngine;
using System.Linq;
using Unity.VisualScripting;

public class IllusionStateApplier : MonoBehaviour
{
    public PlatformData platformData;

    private Platform platform;

    void Awake()
    {
        platform = GetComponent<Platform>();
    }

    void Start()
    {
        UpdateIllusionState();
    }

    public void OnRotationFinished()
    {
        ClearIllusion();
        UpdateIllusionState();
    }

    void UpdateIllusionState()
    {
        if (platformData == null) return;

        Quaternion currentRotation = transform.rotation;
        // INIT
        bool isIllusionActive = false;

        foreach (var state in platformData.illusionStates)
        {
            Debug.Log($"[StateApplier] [{string.Join(", ", state.illusionAngles.Select(q => q.ToString()))}] and {currentRotation}");

            if (state.illusionAngles.Any(q => Quaternion.Angle(q, currentRotation) < 0.01f))
            {
                Debug.Log("[StateApplier] something is true");
                ApplyIllusion(state);
                isIllusionActive = true;
                break;
            }
        }

        // NO CONDITION FOUND
        if (!isIllusionActive)
        {
            foreach (var plane in platform.illusionPlane)
            {
                plane.SetActive(false);
            }
        }
    }

    private void ApplyIllusion(IllusionState state)
    {
        if (state.isPlayerOnTop)
        {
            CameraStackController.instance.RenderPlayerAsTop();
        }
        else
        {
            CameraStackController.instance.RenderPlanesAsTop();
        }

        foreach (var plane in state.illusionPlaneSet)
        {
            plane.SetActive(true);
            Debug.Log($"[StateApplier] {string.Join(", ", state.illusionPlaneSet.Select(q => q.ToString()))} planes should be shown");
        }

        foreach (var connection in state.walkableConnections)
        {
            connection.fromCube.adjacentCubes[connection.axis] = connection.toCube;
            // positive axis
            if (connection.axis % 2 == 0)
            {
                connection.toCube.adjacentCubes[connection.axis + 1] = connection.fromCube;
            }
            // negative axis
            else
            {
                connection.toCube.adjacentCubes[connection.axis - 1] = connection.fromCube;
            }
        }
    }

    private void ClearIllusion()
    {
        CameraStackController.instance.RenderPlayerAsTop();

        foreach (var plane in platform.illusionPlane)
        {
            plane.SetActive(false);
        }

        foreach (var cube in platform.cubes)
        {
            cube.ClearAdjacent();
        }

        Debug.Log($"Platform {platform} illusion state CLEARED");
    }
}