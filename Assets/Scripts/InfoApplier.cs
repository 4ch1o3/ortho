using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class InfoApplier : MonoBehaviour
{
    PlatformFromJson platformInfo;
    Platform targetPlatform;
    GameObject player;
    Detector detector;

    List<Quaternion> quaternions = new List<Quaternion>();

    void Start()
    {
        player = GameObject.Find("Player");
        detector = player.GetComponent<Detector>();
        targetPlatform = GameObject.Find($"Platform1").GetComponent<Platform>();
    }

    public void Setup()
    {
        JsonReader.ReadJson();
        // Debug.Log("setup called");

        platformInfo = JsonReader.json;
        if (platformInfo == null)
        {
            Debug.Log("null json. stopping");
            EditorApplication.isPaused = true;
            return;
        }

        Quaternion angle = targetPlatform.transform.rotation;

        foreach (var r in platformInfo.quaternions)
        {
            quaternions.Add(new Quaternion(r.value[0], r.value[1], r.value[2], r.value[3]));
        }

        foreach (Quaternion q in quaternions)
        {
            if (Quaternion.Angle(q, angle) == 0)
            {
                UpdateWalkable();
                return;
            }
            // else
            // {
            //     continue;
            // }
        }
    }

    private void UpdateWalkable()
    {
        foreach (var cube in platformInfo.cubes)
        {
            Walkable editTarget;
            editTarget = GameObject.Find($"{cube.name}").GetComponent<Walkable>();

            foreach (var adjacent in cube.adjacents)
            {
                editTarget.adjacentCubes[adjacent.axis] = GameObject.Find($"{adjacent.walkable}").GetComponent<Walkable>();
            }
        }
    }
}
