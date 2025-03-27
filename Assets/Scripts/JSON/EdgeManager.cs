using UnityEngine;

public class EdgeManager : MonoBehaviour
{
    void Start()
    {
        ReadJson();
    }
    void ReadJson() {
        var loadedJson = Resources.Load<TextAsset>("test");
        EdgeStatus status = JsonUtility.FromJson<EdgeStatus>(loadedJson.ToString());

        // Debug.Log($"{status.id}, {status.axisDirection}, {status.isActive}");
    }
}