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
            // Debug.Log($"[StateApplier] [{string.Join(", ", state.illusionAngles.Select(q => q.ToString()))}] and {currentRotation}");

            if (state.illusionAngles.Any(q => Quaternion.Angle(q, currentRotation) < 0.01f))
            {
                ApplyIllusion(state);
                isIllusionActive = true;
                break;
            }
        }

        // NO CONDITION FOUND
        if (!isIllusionActive)
        {
            Debug.Log("[StateApplier] no condition found, set planes to false");
            foreach (var plane in platform.illusionPlane)
            {
                plane.SetActive(false);
            }
        }
    }

    private void ApplyIllusion(IllusionState state)
    {
        Debug.Log($"[IllusionStateApplier] ApplyIllusion on {platform}");
        if (state.isPlayerOnTop)
        {
            CameraStackController.instance.RenderPlayerAsTop();
        }
        else
        {
            CameraStackController.instance.RenderPlanesAsTop();
        }

        foreach (var plane in platform.illusionPlane)
        {
            if (state.illusionPlaneSet.Any(statePlane => statePlane.name == plane.name))
            {
                plane.SetActive(true);
            }
        }

        foreach (var connection in state.walkableConnections)
        {
            Walkable fromCube = platform.cubes.FirstOrDefault(c => c.name == connection.fromCube.name);
            Walkable toCube = platform.cubes.FirstOrDefault(c => c.name == connection.toCube.name);

            if (fromCube != null && toCube != null)
            {
                fromCube.adjacentCubes[connection.axis] = toCube;
                // Debug.Log($"result: {fromCube.name}, {fromCube.adjacentCubes[connection.axis]} on {connection.axis}");

                if (connection.axis % 2 == 0) // Positive axis
                {
                    toCube.adjacentCubes[connection.axis + 1] = fromCube;
                    Debug.Log($"result: {toCube.name}, {toCube.adjacentCubes[connection.axis + 1]} on {connection.axis+1}");
                }
                else // Negative axis
                {
                    toCube.adjacentCubes[connection.axis - 1] = fromCube;
                    Debug.Log($"result: {toCube.name}, {toCube.adjacentCubes[connection.axis - 1]} on {connection.axis-1}");
                }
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

        // foreach (var cube in platform.cubes)
        // {
        //     cube.ClearAdjacent();
        // }

        Debug.Log($"Platform {platform} illusion state CLEARED");
    }
}