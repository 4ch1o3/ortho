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

    [Header("Adjacent Cubes")]
    [Header("Adjacent Nodes")]
    public List<Walkable> adjacentCubes = new List<Walkable>();

    [Header("Walk Points")]
    // Pair by (axis, position)
    public Dictionary<Vector3, Vector3> walkPoints = new Dictionary<Vector3, Vector3>();

    public int count = 0;

    static Vector3 x = Vector3.right;
    static Vector3 neg_x = -Vector3.right;

    static Vector3 y = Vector3.up;
    static Vector3 neg_y = -Vector3.up;

    static Vector3 z = Vector3.forward;
    static Vector3 neg_z = -Vector3.forward;
    List<Vector3> axes = new List<Vector3> {
        x, neg_x,
        y, neg_y,
        z, neg_z
    };

    void Start()
    {
        foreach (Vector3 ax in axes) {
            SetWalkPoint(ax);
        }
    }

    /*
    Detect object in the path of the ray, directed to each axis
    */
    private bool IsConnected(Vector3 axis) {
        Vector3 currentpos = transform.position;

        if (Physics.Raycast(currentpos, axis, out RaycastHit hit)) {
            if (!adjacentCubes.Contains(hit.collider.GetComponent<Walkable>()) && hit.collider.GetComponent<Walkable>() != null) {
                adjacentCubes.Add(hit.collider.GetComponent<Walkable>());
            }
            // Gizmos.DrawLine(currentpos, hit.collider.transform.position);
            return true;
        }
        return false;
    }

    private void SetWalkPoint(Vector3 axis) {
        Vector3 currentPos = transform.position;
        Vector3 pointPos;
        
        pointPos = currentPos + axis * walkPointOffset;
        if (!IsConnected(axis)) {
            walkPoints.TryAdd(axis, pointPos);
        }
    }

    /* 
        Get walkpoint by its axis direction
    */
    public Vector3 GetWalkPoint(Vector3 axis) {
        return walkPoints[axis];
    }

    public bool ConnectWalkPoints(Walkable neighbor, Vector3 axis, out (Vector3, Vector3) edge) {
        if (walkPoints.ContainsKey(axis) && neighbor.walkPoints.ContainsKey(axis)) {
            Vector3 startWalkPoint = walkPoints[axis];
            Vector3 endWalkPoint = neighbor.walkPoints[axis];

            // EdgeStatus edge = new EdgeStatus {
            //     id = count,
            //     axisDirection = axis.ToString(),
            //     isActive = true
            // };

            // Gizmos.DrawLine(startWalkPoint, endWalkPoint);
            Debug.Log("start: " + startWalkPoint + ", end:  " + endWalkPoint);
            edge = (startWalkPoint, endWalkPoint);
            return true;
        }
        edge = default; 
        return false;
    }

    /*
        Draw walkpoint gizmos when selected
    */
    private void OnDrawGizmos()
    {
        // Draw Walk Point Gizmo
        foreach (Vector3 ax in axes) {
            // Visual help
            if (ax == x || ax == neg_x) Gizmos.color = new Color32(255, 86, 74, 255); 
            else if (ax == y || ax == neg_y) Gizmos.color = new Color32(109, 189, 57, 255);
            else if (ax == z || ax == neg_z) Gizmos.color = new Color32(67, 152, 217, 255);

            SetWalkPoint(ax); 

            Vector3 pos;
            if (walkPoints.TryGetValue(ax, out pos))
            if (walkPoints.TryGetValue(ax, out pos))
                Gizmos.DrawSphere(pos, .1f);
            

            foreach (Walkable neighbor in adjacentCubes) {
                (Vector3 start, Vector3 end) edge;

                if (ConnectWalkPoints(neighbor, ax, out edge)) {
                    Gizmos.DrawLine(edge.start, edge.end);
                }
            }
        } 

    }

    // Draw Edge Gizmo
    
}