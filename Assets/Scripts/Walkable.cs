using System.Collections.Generic;
// using System.Numerics;
using UnityEngine;
using UnityEngine.Animations;

public class Walkable : MonoBehaviour
{
    [Header("Set Pivot")]
    public bool isPivot;
    [Header("Node type")]
    public bool isStartNode;
    public bool isEndNode;

    [Header("Offsets")]
    public float walkPointOffset = 0.5f;

    [Header("Detect overlapping")]
    public float sphereRadius;

    [Header("Adjecent Nodes")]
    public List<Walkable> adjecentNodes = new List<Walkable>();


    void Start()
    {
    
    }
    public Vector3? GetWalkPoint(Vector3 axis) {
        Vector3 currentPos = transform.position;
        Vector3 pointPos;

        
        pointPos = currentPos + axis * walkPointOffset;
        if (IsConnected(axis)) return null;
        
        return pointPos;
    }

    /*
        Draw walkpoint gizmos and edge between adjecent nodes when object is selected.
    */
    private void OnDrawGizmosSelected()
    {
        Vector3 x = transform.right;
        Vector3 neg_x = -transform.right;

        Vector3 y = transform.up;
        Vector3 neg_y = -transform.up;

        Vector3 z = transform.forward;
        Vector3 neg_z = -transform.forward;

        Gizmos.color = Color.red;
        
        List<Vector3> axis = new List<Vector3>
        {
            x,
            neg_x,
            y,
            neg_y,
            z,
            neg_z,
        };
        
        // Draw Walk Point Gizmo
        foreach (Vector3 ax in axis) {
            // Visual help
            if (ax == x || ax == neg_x) Gizmos.color = new Color32(255, 86, 74, 255); 
            else if (ax == y || ax == neg_y) Gizmos.color = new Color32(109, 189, 57, 255);
            else if (ax == z || ax == neg_z) Gizmos.color = new Color32(67, 152, 217, 255);

            if (GetWalkPoint(ax) != null) {
                Gizmos.DrawSphere((Vector3) GetWalkPoint(ax), .1f);
            }
        } 
    }

    /*
    Detect object in the path of the ray, directed to each axis
    */
    private bool IsConnected(Vector3 axis) {
        Vector3 currentpos = transform.position;

        if (Physics.Raycast(currentpos, axis, out RaycastHit hit)) {
            Debug.Log("object " + gameObject.name + " hits collider: " + hit.collider + " at position: " + hit.distance);
            Gizmos.DrawLine(currentpos, hit.collider.transform.position);
            return true;
        }
        return false;
    }

}