using System;
using System.Collections.Generic;
using UnityEngine;


#if UNITY_EDITOR
using UnityEditor;
#endif


public class Walkable : MonoBehaviour
{
    [Header("Set Pivot")]
    public bool isPivot;

    [Header("Node type")]
    public bool isFixedStart;
    public bool isFixedEnd;
    public bool isStartNode;
    public bool isEndNode;

    [Header("Offsets")]
    public float walkPointOffset = 0.5f;

    [Header("Adjacent Cubes")]
    public List<Walkable> adjacentCubes = new List<Walkable>();

    [Header("Walk Points")]
    // Pair by (axis, position)
    public Dictionary<Vector3, Vector3> walkPoints = new Dictionary<Vector3, Vector3>();

    static Vector3 x = Vector3.right;
    static Vector3 neg_x = -Vector3.right;

    static Vector3 y = Vector3.up;
    static Vector3 neg_y = -Vector3.up;

    static Vector3 z = Vector3.forward;
    static Vector3 neg_z = -Vector3.forward;
    public List<Vector3> axes = new List<Vector3> {
        // x, neg_x,
        // y, neg_y,
        // z, neg_z
    }; 

    void Start()
    {
        SetAxes();
        foreach (Vector3 ax in axes) {
            SetWalkPoint(ax);
        //     Vector3 wp;
        //     GetWalkPoint(ax, out wp);
            // Debug.Log($"{gameObject.name}'s walkpoint: {wp} on axis {ax}");
        }
    }

    void Update()
    {
        Clear();
        SetAxes();
        SceneView.RepaintAll();
        foreach (Vector3 ax in axes) {
            SetWalkPoint(ax);
        }
    }

    void SetAxes() {
        axes.Clear();
        Vector3 x = transform.right;
        Vector3 neg_x = -transform.right;
        Vector3 y = transform.up;
        Vector3 neg_y = -transform.up;
        Vector3 z = transform.forward;
        Vector3 neg_z = -transform.forward;

        axes.Add(x);
        axes.Add(neg_x);
        axes.Add(y);
        axes.Add(neg_y);
        axes.Add(z);
        axes.Add(neg_z);
    }

    /*
        Detect object in the path of the ray, directed to each axis
    */
    private bool IsConnected(Vector3 localAxis) {
        Vector3 currentpos = transform.position;
        Vector3 rayDirection = transform.TransformDirection(localAxis); // convert to world Axis

        if (Physics.Raycast(currentpos, rayDirection, out RaycastHit hit, walkPointOffset * 2)) {
            Walkable walkableHit = hit.collider.GetComponent<Walkable>();
            if (!walkableHit) {
                return false;
            }

            if (!adjacentCubes.Contains(walkableHit) && walkableHit != null) {
                adjacentCubes.Add(walkableHit);
            }
            return true;
        }
        return false;
    }

    /*
        Make Walkpoint if facing empty space
    */
    private void SetWalkPoint(Vector3 localAxis) {
        Vector3 worldAxis = transform.TransformDirection(localAxis);
        Vector3 currentPos = transform.position;
        Vector3 pointPos;
        
        pointPos = currentPos + worldAxis * walkPointOffset;
        
        if (!IsConnected(localAxis)) {
            walkPoints.TryAdd(localAxis, pointPos);
        }
    }

    /* 
        Get walkpoint by its axis direction
    */
    public bool GetWalkPoint(Vector3 localAxis, out Vector3 position) {
        foreach (Vector3 key in walkPoints.Keys) {
            if (Vector3.Distance(key, localAxis) < 0.01f) {
                position = walkPoints[key];
                return true;
            }
        }
        position = default;
        return false;
    }

    /*
        Return two walkpoint as starting and ending point
    */ 
    public bool ConnectWalkPoints(Walkable neighbor, Vector3 axis, out (Vector3, Vector3) edge) {
        if (walkPoints == null || neighbor.walkPoints == null) {
            edge = default;
            return false;
        }
        if (walkPoints.ContainsKey(axis) && neighbor.walkPoints.ContainsKey(axis)) {
            Vector3 startWalkPoint = walkPoints[axis];
            Vector3 endWalkPoint = neighbor.walkPoints[axis];

            edge = (startWalkPoint, endWalkPoint);
            return true;
        }
        edge = default; 
        return false;
    }

    void Clear() {
        walkPoints.Clear();
        adjacentCubes.Clear();
    }

    /*
        Draw gizmos
    */
    private void OnDrawGizmos()
    {
        // Draw Walk Point Gizmo
        // should use world axis
        foreach (Vector3 ax in axes) {
            // Visual help
            if (ax == x || ax == neg_x) Gizmos.color = new Color32(255, 86, 74, 255); 
            else if (ax == y || ax == neg_y) Gizmos.color = new Color32(109, 189, 57, 255);
            else if (ax == z || ax == neg_z) Gizmos.color = new Color32(67, 152, 217, 255);

            Vector3 pos;
            if (walkPoints.TryGetValue(ax, out pos))
            if (walkPoints.TryGetValue(ax, out pos))
                Gizmos.DrawSphere(pos, .1f);

            // Draw Edge Gizmo between two adjacent walkpoints
            foreach (Walkable neighbor in adjacentCubes) {
                (Vector3 start, Vector3 end) edge;

                try {
                    ConnectWalkPoints(neighbor, ax, out edge); 
                    Gizmos.DrawLine(edge.start, edge.end);
                } catch (NullReferenceException) {
                    
                }
            }
        } 
    }
}