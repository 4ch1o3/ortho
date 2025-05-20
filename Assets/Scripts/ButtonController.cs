using UnityEngine;
using UnityEngine.UI;

public class ButtonController : MonoBehaviour
{

    public Button setupButton;
    public Button updateButton;
    public Button rotatePlayerButton;
    public Button rotateToAngleButton;
    public Button startButton;

    PlatformFromJson platformInfo;
    Platform targetPlatform;
    
    void Start()
    {
        setupButton.onClick.AddListener(() => Setup());

        platformInfo = EdgeManager.json;
        targetPlatform = GameObject.Find($"Platform{platformInfo.platformId}").GetComponent<Platform>();

    }

    void Setup()
    {
        EdgeManager.ReadJson();
        Debug.Log("setup called");
    }

    void UpdateWalkable()
    {
        Debug.Log($"Target Platform: {targetPlatform}");

        foreach (var cube in platformInfo.cubes)
        {
            Debug.Log($"Cube: {cube}");
            Walkable editTarget;
            editTarget = GameObject.Find("cube").GetComponent<Walkable>();
            Quaternion targetRotation = targetPlatform.transform.rotation;

            // switch (targetRotation)
            // {
            //     case targetRotation.eulerAngles(0):
            //         break;
            //     case 90:
            //         break;
            //     case 180:
            //         break;
            //     case 270:
            //     default: break;
            // }
            foreach (var adjacent in cube.adjacents) {
            

                
                
                    // Debug.Log($"axis: {target.axis}, walkable: {target.walkable}");
                }
            }
        }
        
            // axisIndex = GameManager.GetAxisIndex();
            // editTarget.adjacentCubes[]
    
}
