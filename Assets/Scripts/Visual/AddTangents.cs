using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
[ExecuteInEditMode] // This makes it run in the editor, too!
public class AddTangents : MonoBehaviour
{
    void Awake()
    {
        MeshFilter meshFilter = GetComponent<MeshFilter>();
        
        // This check prevents it from running over and over in Edit Mode
        if (meshFilter.sharedMesh == null) return;
        
        // 1. Create a new, unique instance of the mesh
        Mesh meshInstance = Instantiate(meshFilter.sharedMesh);
        
        // 2. Assign this new, unique mesh back to this object
        meshFilter.mesh = meshInstance;
        
        // 3. NOW calculate tangents on our safe, unique copy
        meshInstance.RecalculateTangents();
    }
}