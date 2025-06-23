using System;
using UnityEngine;
using UnityEngine.UI;

public class InfoApplier : MonoBehaviour
{
    PlatformFromJson platformInfo;
    Platform targetPlatform;
    GameObject player;

    void Start()
    {
        player = GameObject.Find("Player");
        targetPlatform = GameObject.Find($"Platform1").GetComponent<Platform>();
    }

    public void Setup()
    {
        JsonManager.ReadJson();
        // Debug.Log("setup called");

        UpdateWalkable();
    }

    private void UpdateWalkable()
    {
        // Debug.Log($"Target Platform: {targetPlatform}");

        platformInfo = JsonManager.json;
        if (platformInfo == null)
        {
            Debug.Log("null json. stopping");
            return;
        }
        foreach (var cube in platformInfo.cubes)
        {
            Walkable editTarget;
            editTarget = GameObject.Find($"{cube.name}").GetComponent<Walkable>();
            Vector3 targetRotation = targetPlatform.transform.rotation.eulerAngles;

            foreach (var adjacent in cube.adjacents)
            {
                // TODO: positive modular operation for comparison
                Vector3 angle = new Vector3(adjacent.platformAngle[0], adjacent.platformAngle[1], adjacent.platformAngle[2]); // unpacking int array

                if (angle != targetPlatform.transform.rotation.eulerAngles) continue;

                if (targetPlatform.transform.rotation.eulerAngles == angle)
                {
                    foreach (var target in adjacent.targets)
                    {
                        editTarget.adjacentCubes[target.axis] = GameObject.Find($"{target.walkable}").GetComponent<Walkable>();
                    }
                }
                else
                {
                    break;
                }
            }
        }
    }

     

    
}
