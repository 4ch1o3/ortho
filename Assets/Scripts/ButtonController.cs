using System;
using UnityEngine;
using UnityEngine.UI;

public class ButtonController : MonoBehaviour
{

    public Button setupButton;

    // public Button startButton;

    PlatformFromJson platformInfo;
    Platform targetPlatform;
    GameObject player;

    void Start()
    {
        player = GameObject.Find("Player");
        
        setupButton.onClick.AddListener(() => Setup());

        // rotateX.onClick.AddListener(() => RotateX());
        // rotateY.onClick.AddListener(() => RotateY());
        // rotateZ.onClick.AddListener(() => RotateZ());

        // targetPlatform = GameObject.Find($"Platform{platformInfo.platformId}").GetComponent<Platform>();
        targetPlatform = GameObject.Find($"Platform1").GetComponent<Platform>();
    }

    // private void ManualUpdate(Walkable target)
    // {
    //     target.ManualWalkpointUpdate();
    // }

    void Setup()
    {
        JsonManager.ReadJson();
        Debug.Log("setup called");

        UpdateWalkable();
    }

    void UpdateWalkable()
    {
        Debug.Log($"Target Platform: {targetPlatform}");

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

            Debug.Log($"targetRotation: {targetRotation}");
            

            foreach (var adjacent in cube.adjacents)
            {
                // TODO: positive modular operation for comparison
                Vector3 angle = new Vector3(adjacent.platformAngle[0], adjacent.platformAngle[1], adjacent.platformAngle[2]); // unpacking int array

                if (angle != targetPlatform.transform.rotation.eulerAngles) continue;

                Debug.Log($"adj.platformAngle: {adjacent.platformAngle[0]}, {adjacent.platformAngle[1]}, {adjacent.platformAngle[2]}, angle: {angle}");
                if (targetPlatform.transform.rotation.eulerAngles == angle)
                {
                    foreach (var target in adjacent.targets)
                    {
                        Debug.Log($"{target.axis}, {target.walkable}");
                        
                        editTarget.adjacentCubes[target.axis] = GameObject.Find($"{target.walkable}").GetComponent<Walkable>();
                        print(editTarget.adjacentCubes[target.axis]);
                        

                        // startButton.onClick.AddListener(() => {} );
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
