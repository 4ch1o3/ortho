 

using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

[System.Serializable]
public class Walkpoint
{
    public bool isEnabled;
    public Vector3 localPosition;
    public Vector3 worldPosition;
    LayerMask walkableLayerMask;

    // READ-ONLY
    public Walkable parent { get; private set; }


    // constructor
    public Walkpoint(Walkable parent)
    {
        this.parent = parent;

        walkableLayerMask = LayerMask.GetMask("Walkable");
        UpdateWorldPos();
        UpdateState();
    }

    public void UpdateWorldPos()
    {
        worldPosition = parent.transform.position + parent.transform.TransformDirection(localPosition) * 0.5f;
        Invalidate();
    }

    public void UpdateState()
    {
        Ray ray = new Ray(worldPosition, parent.transform.TransformDirection(localPosition.normalized));
        isEnabled = !Physics.Raycast(ray, 0.5f, walkableLayerMask);
    }

    private void Invalidate()
    {
        if (SceneManager.GetActiveScene() != SceneManager.GetSceneByName("PlayStage")) return;
        if (worldPosition == Vector3.zero)
        {
            // Debug.LogWarning("Invalid point exist");
            isEnabled = false;
            EditorApplication.isPlaying = false;
        }
    }
}