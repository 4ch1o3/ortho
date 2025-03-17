using System.Collections.Generic;
using UnityEngine;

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


    public Vector3? GetWalkPoint(Vector3 axis) {
        Vector3 currentPos = transform.position;
        Vector3 pointPos;

        pointPos = currentPos + axis * walkPointOffset;
        
        if (isConnected(axis)) return null;
        return pointPos;
        
    }

    private void OnDrawGizmos()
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
        
        foreach (Vector3 ax in axis) {
            if (GetWalkPoint(ax) != null) {
                Gizmos.DrawSphere((Vector3) GetWalkPoint(ax), .1f);
            }
        }
    }

    private bool isConnected(Vector3 axis) {
        RaycastHit hit;
        Vector3 currentpos = transform.position;

        if (Physics.Raycast(currentpos, axis, out hit)) {
            return true;
        }
        return false;
    }
}
