using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public class PlatformFromJson
{
    public int platformId;
    public int type;
    public List<WalkableModel> cubes;
}

[System.Serializable]
public class WalkableModel
{
    public string name;
    public List<AdjacentInfo> adjacents;
}

[System.Serializable]
public class AdjacentInfo
{
    public int[] platformAngle;
    public List<TargetInfo> targets;
    // public Walkable deactivate;
}

[System.Serializable]
public class TargetInfo
{
    public int axis;
    public string walkable;
}

public class JsonManager : MonoBehaviour
{
    public static PlatformFromJson json;
    void Start()
    {
        ReadJson();
    }
    public static void ReadJson() {
        var loadedJson = Resources.Load<TextAsset>("test");
        json = JsonUtility.FromJson<PlatformFromJson>(loadedJson.text);

        // Debug.Log($"platform id: {json.platformId}");
        // Debug.Log($"type: {json.type}");
        // foreach (var cube in json.cubes) {
        //     Debug.Log($"Cube: {cube.name}");
        //     foreach (var adjacent in cube.adjacents) {
        //         Debug.Log($"Angle: {adjacent.platformAngle[0]}, {adjacent.platformAngle[1]}, {adjacent.platformAngle[2]}");
        //         foreach (var target in adjacent.targets) {
        //             Debug.Log($"axis: {target.axis}, walkable: {target.walkable}");
        //         }
        //     }
        // }
    }
}