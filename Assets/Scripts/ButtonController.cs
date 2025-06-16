// using System;
// using UnityEngine;
// using UnityEngine.UI;

// public class ButtonController : MonoBehaviour
// {

//     public Button setupButton;
//     // public Button updateButton;
//     // public Button rotatePlayerButton;
//     // public Button rotateToAngleButton;
//     public Button rotateX;
//     public Button rotateY;
//     public Button rotateZ;
//     public Button startButton;

//     PlatformFromJson platformInfo;
//     Platform targetPlatform;
//     GameObject player;

//     void Start()
//     {
//         player = GameObject.Find("Player");
        
//         setupButton.onClick.AddListener(() => Setup());
//         rotateX.onClick.AddListener(() => RotateX());
//         rotateY.onClick.AddListener(() => RotateY());
//         rotateZ.onClick.AddListener(() => RotateZ());

//         // targetPlatform = GameObject.Find($"Platform{platformInfo.platformId}").GetComponent<Platform>();
//         targetPlatform = GameObject.Find($"Platform1").GetComponent<Platform>();
//     }

//     // private void ManualUpdate(Walkable target)
//     // {
//     //     target.ManualWalkpointUpdate();
//     // }

//     void Setup()
//     {
//         JsonManager.ReadJson();
//         Debug.Log("setup called");

//         UpdateWalkable();
//     }

//     void UpdateWalkable()
//     {
//         Debug.Log($"Target Platform: {targetPlatform}");

//         platformInfo = JsonManager.json;
//         if (platformInfo == null)
//         {
//             Debug.Log("null json. stopping");
//             return;
//         }
//         foreach (var cube in platformInfo.cubes)
//         {
//             Walkable editTarget;
//             editTarget = GameObject.Find($"{cube.name}").GetComponent<Walkable>();
//             Vector3 targetRotation = targetPlatform.transform.rotation.eulerAngles;

//             Debug.Log($"targetRotation: {targetRotation}");
            

//             foreach (var adjacent in cube.adjacents)
//             {
//                 // TODO: positive modular operation for comparison
//                 Vector3 angle = new Vector3(adjacent.platformAngle[0], adjacent.platformAngle[1], adjacent.platformAngle[2]); // unpacking int array

//                 if (angle != targetPlatform.transform.rotation.eulerAngles) continue;

//                 Debug.Log($"adj.platformAngle: {adjacent.platformAngle[0]}, {adjacent.platformAngle[1]}, {adjacent.platformAngle[2]}, angle: {angle}");
//                 if (targetPlatform.transform.rotation.eulerAngles == angle)
//                 {
//                     foreach (var target in adjacent.targets)
//                     {
//                         Debug.Log(target);
//                         editTarget.Clear();
//                         Debug.Log($"{target.axis}, {target.walkable}");

//                         editTarget.adjacentCubes[target.axis] = GameObject.Find($"{target.walkable}").GetComponent<Walkable>();

//                 startButton.onClick.AddListener(() => ManualUpdate(editTarget));
//                     }
//                 }
//                 else
//                 {
//                     break;
//                 }
//             }
//         }
//     }

//     void RotateX()
//     {
//         player.transform.rotation *= Quaternion.LookRotation(new Vector3(1, 0, 0));
//     }

//     void RotateY()
//     {
//         player.transform.rotation *= Quaternion.LookRotation(new Vector3(0, 1, 0));
//     }

//     void RotateZ()
//     {
//         player.transform.rotation *= Quaternion.LookRotation(new Vector3(0, 0, 1));
//     }
// }
