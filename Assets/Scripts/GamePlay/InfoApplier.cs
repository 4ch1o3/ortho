using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class InfoApplier : MonoBehaviour
{
    public JsonReader jsonReader;
    bool isIllusionAngle = false;
    PlatformFromJson platformInfo;
    Platform targetPlatform;
    GameObject player;
    Detector detector;
    List<GameObject> plane = new List<GameObject>();

    public List<Quaternion> quaternions = new List<Quaternion>();

    void Start()
    {
        player = GameObject.Find("Player");
        detector = player.GetComponent<Detector>();

        // INIT
        targetPlatform = PlatformController.instance.currentPlatform;
        jsonReader.ReadJson(targetPlatform.id);
        // targetPlatform = GameObject.Find($"Platform1").GetComponent<Platform>();
        plane = targetPlatform.illusionPlane;
    }

    public void ChangeApplyTarget(Platform newPlatform)
    {
        targetPlatform = newPlatform;
        quaternions.Clear();
        jsonReader.ReadJson(targetPlatform.id);
        // Debug.Log("json read try: "+ targetPlatform.id);
        plane = newPlatform.illusionPlane;
    }

    public void Setup(Platform targetPlatform)
    {
        // targetPlatform = PlatformController.instance.currentPlatform;

        platformInfo = JsonReader.json;
        if (platformInfo == null)
        {
            // Debug.Log("null json. stopping");
            EditorApplication.isPaused = true;
            return;
        }

        Quaternion angle = targetPlatform.transform.rotation;

        foreach (var targetCase in platformInfo.targetCases) {
            foreach (var r in targetCase.quaternions)
            {
                quaternions.Add(new Quaternion(r.value[0], r.value[1], r.value[2], r.value[3]));
            }


            foreach (Quaternion q in quaternions)
            {
                isIllusionAngle = false;
                TogglePlane();
                CameraStackController.instance.RenderPlanesAsTop();

                if (Quaternion.Angle(q, angle) < 0.01f)
                {
                    isIllusionAngle = true;
                    TogglePlane();
                    UpdateWalkable();
                    CameraStackController.instance.RenderPlayerAsTop();

                    return;
                }
            }
        }
        
    }

    private void UpdateWalkable()
    {
        Debug.Log(targetPlatform);
        foreach (var targetCase in platformInfo.targetCases)
        {
            foreach (var cube in targetCase.cubes)
            {
                Walkable editTarget;
                editTarget = targetPlatform.transform.Find($"{cube.name}").GetComponent<Walkable>();
                editTarget = GameObject.Find($"{cube.name}").GetComponent<Walkable>();

                foreach (var adjacent in cube.adjacents)
                {
                    editTarget.adjacentCubes[adjacent.axis] = GameObject.Find($"{adjacent.walkable}").GetComponent<Walkable>();
                    Debug.Log($"{editTarget}, {adjacent.walkable}");
                }
            }
        }

    }

    private void TogglePlane()
    {
        // print("toggle");
        foreach (GameObject p in plane)
        {
            p.SetActive(isIllusionAngle);
        }
    }
}
