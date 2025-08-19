using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public class PlatformFromJson
{
    public int platformId;
    public int type;
    public List<TargetCase> targetCases;
    // public List<PlatformAngle> quaternions;
    // public List<WalkableModel> cubes;
}

[System.Serializable]
public class TargetCase
{
    public List<PlatformAngle> quaternions;
    public List<WalkableModel> cubes;

}

[System.Serializable]
public class PlatformAngle
{
    public List<float> value;
}

[System.Serializable]
public class WalkableModel
{
    public string name;
    public List<TargetInfo> adjacents;
}

[System.Serializable]
public class TargetInfo
{
    public int axis;
    public string walkable;
}

public class JsonReader : MonoBehaviour
{
    public static PlatformFromJson json;
    void Awake()
    {
        ReadJson(0);
    }
    public void ReadJson(int platformId)
    {
        string targetFileName = "platform" + platformId;
        var loadedJson = Resources.Load<TextAsset>(targetFileName);
        // Debug.Log("$$$Loadedjson" + loadedJson);
        json = JsonUtility.FromJson<PlatformFromJson>(loadedJson.text);
    }
}