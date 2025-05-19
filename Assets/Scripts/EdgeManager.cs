using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[System.Serializable]
public class WalkableModel
{
    public string name;
    public List<AdjacentInfo> adjacents;
}

[System.Serializable]
public class AdjacentInfo
{
    public int angle;
    public List<TargetInfo> targets;
}

[System.Serializable]
public class TargetInfo
{
    public int axis;
    public string walkable;
}

public class EdgeManager : MonoBehaviour
{
    void Start()
    {
        ReadJson();
    }
    public static void ReadJson() {
        var loadedJson = Resources.Load<TextAsset>("test");
        WalkableModel json = JsonUtility.FromJson<WalkableModel>(loadedJson.text);

        Debug.Log($"Name: {json.name}");
        foreach (var adjacent in json.adjacents) {
            Debug.Log($"Angle: {adjacent.angle}");
            foreach (var target in adjacent.targets) {
                Debug.Log($"→ axis: {target.axis}, walkable: {target.walkable}");
            }
        }
    }
}