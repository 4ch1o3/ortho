using UnityEngine;
using System.Linq;
using System.Collections.Generic;

public class IllusionStateApplier : MonoBehaviour
{
    public PlatformData platformData;

    private Platform platform;
    private List<Vector3> planeNormals = new List<Vector3>();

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
        int stateIdx = 0;
        if (platformData == null) return;

        Quaternion currentRotation = transform.rotation;
        // INIT
        bool isIllusionActive = false;

        foreach (var state in platformData.illusionStates)
        {
            // Debug.Log($"[StateApplier] [{string.Join(", ", state.illusionAngles.Select(q => q.ToString()))}] and {currentRotation}");

            if (state.illusionAngles.Any(q => Quaternion.Angle(q, currentRotation) < 0.01f))
            {
                Debug.Log($"[IllusionStateApplier] state index: {stateIdx}");
                ApplyIllusion(state);
                isIllusionActive = true;
                break;
            }
            stateIdx++;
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
        // if (state.isPlayerOnTop)
        // {

        //     CameraStackController.instance.RenderPlayerAsTop();
        // }
        // else
        // {
        //     CameraStackController.instance.RenderPlanesAsTop();
        // }

        PlayerController.instance.currentSetter.SelectCurrent();
        foreach (var plane in platform.illusionPlane)
        {
            if (state.illusionPlaneSet.Any(statePlane => statePlane.name == plane.name))
            {
                MeshFilter planeMeshFilter = plane.GetComponent<MeshFilter>();
                plane.SetActive(true);

                Debug.Log($"{plane.transform.TransformDirection(planeMeshFilter.mesh.normals[0])}");

                planeNormals.Add(plane.transform.TransformDirection(planeMeshFilter.mesh.normals[0]));

            }
        }

        if (planeNormals.Count() != 0)
        {
            foreach (Vector3 normal in planeNormals)
            {
                if (Vector3.Dot(normal, (PlayerController.instance.currentAxis)) > 0.99f) 
                {
                    Debug.Log($"{normal}, {(PlayerController.instance.currentAxis)}");
                    CameraStackController.instance.RenderPlayerAsTop();
                    break;
                }
                else
                {
                    Debug.Log($"{normal}, {PlayerController.instance.transform.TransformDirection(PlayerController.instance.currentAxis)}");
                }

                CameraStackController.instance.RenderPlanesAsTop();
            }
        }
        

        foreach (var connection in state.walkableConnections)
        {
            Walkable fromCube = platform.cubes.FirstOrDefault(c => c.name == connection.fromCube.name);
            Walkable toCube = platform.cubes.FirstOrDefault(c => c.name == connection.toCube.name);

            // if (!fromCube)
            // {
            //     // try
            //     // {
            //         GameObject candidate = GameObject.FindGameObjectsWithTag($"Fixed Platform")[0];
            //         Platform candidatePlatform = candidate.GetComponent<Platform>();
            //         fromCube = candidatePlatform.cubes.FirstOrDefault(c => c.name == connection.fromCube.name); 

            //     // } catch (Exception e) {
            //     //     Debug.Log($"[IllusionStateApplier] Not found: {fromCube}, {toCube}");
            //     // }
            // }
            // else if (!toCube)
            // {
            //     // try
            //     // {
            //         GameObject candidate = GameObject.FindGameObjectsWithTag($"Fixed Platform")[0];
            //         Platform candidatePlatform = candidate.GetComponent<Platform>();
            //         toCube = candidatePlatform.cubes.FirstOrDefault(c => c.name == connection.toCube.name);
            //     Debug.Log($"toCube: {toCube}");
            //     // } catch (Exception e) {
            //     //     Debug.Log($"[IllusionStateApplier] Not found: {fromCube}, {toCube}");
            //     // }
            // }

                fromCube.adjacentCubes[connection.axis] = toCube;
                fromCube.points[connection.axis].isEnabled = false;
                Debug.Log($"result: {fromCube.name}, {fromCube.adjacentCubes[connection.axis]} on {connection.axis}");

                if (connection.axis % 2 == 0) // Positive axis
                {
                    toCube.adjacentCubes[connection.axis + 1] = fromCube;
                    toCube.points[connection.axis + 1].isEnabled = false;
                    Debug.Log($"result: {toCube.name}, {toCube.adjacentCubes[connection.axis + 1]} on {connection.axis+1}");
                }
                else // Negative axis
                {
                    toCube.adjacentCubes[connection.axis - 1] = fromCube;
                    toCube.points[connection.axis - 1].isEnabled = false;
                    Debug.Log($"result: {toCube.name}, {toCube.adjacentCubes[connection.axis - 1]} on {connection.axis-1}");
                }
            
        }
    }

    private void ClearIllusion()
    {
        planeNormals.Clear();

        CameraStackController.instance.playerCamera.enabled = false;
        foreach (var plane in platform.illusionPlane)
        {
            plane.SetActive(false);
        }

        Debug.Log($"Platform {platform} illusion state CLEARED");
    }
}