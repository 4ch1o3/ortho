using System;
using System.Collections.Generic;
using UnityEngine;
using NUnit.Framework.Constraints;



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
    public bool isTarget;

    [Header("Offsets")]
    public float walkPointOffset = 0.5f;

    [Header("Adjacent Cubes")]
    // public List<Walkable> _adjacentCubes = new List<Walkable>();
    public Walkable[] adjacentCubes = new Walkable[6];
    

    [Header("Walk Points")]
    // Pair by (axis, position)
    // public Dictionary<Vector3, Vector3> _walkPoints = new Dictionary<Vector3, Vector3>();
    Vector3[] walkPoints = new Vector3[6];
    List<Vector3> detected = new List<Vector3>();

    Vector3[] localAxes = { Vector3.right, -Vector3.right, Vector3.up, -Vector3.up, Vector3.forward, -Vector3.forward };


    PlayerController player;
    PlayerMover mover;


    void Awake()
    {

        for (int i = 0; i < 6; i++)
        {
            // Debug.Log($"idx: {i}, localAxes[idx]: {localAxes[i]}");
            SetWalkPoint(localAxes[i]);
        }

        player = FindAnyObjectByType<PlayerController>();
        mover = FindAnyObjectByType<PlayerMover>();

    }

    void Update()
    {
        Clear();
        // SetLocalAxes();
        SceneView.RepaintAll();
        
        for (int i = 0; i < 6; i++)
        {
            SetWalkPoint(localAxes[i]);
        }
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

            int idx = AxisManager.GetAxisIndex(localAxis);
            if (idx >= 0) {
                // Debug.Log($"gameObject: {gameObject} is connected at direction {idx}");
                adjacentCubes[idx] = walkableHit;
            }
            return true;
        }
        return false;
    }

    /*
        Make Walkpoint if facing empty space
    */
    public void SetWalkPoint(Vector3 localAxis) {
        for (int i = 0; i < 6; i++)
        {
            Vector3 worldAxis = transform.TransformDirection(localAxis);
            Vector3 currentPos = transform.position;
            Vector3 pointPos;
            
            pointPos = currentPos + worldAxis * walkPointOffset;
            
            if (!IsConnected(localAxis)) {
                // walkPoints.TryAdd(localAxis, pointPos);
                int idx = AxisManager.GetAxisIndex(localAxis);
                if (idx >= 0)
                    // Debug.Log($"gameObject: {gameObject.name} adding point idx: {idx}");
                    walkPoints[idx] = pointPos;
            }
        }
    }

    /* 
        Get walkpoint by its axis direction
        if Vector3(0, 0, 0) returns, there is no available walkpoint.
    */
    public Vector3 GetWalkPoint(Vector3 worldAxis) {
        // // Debug.Log("GetWalkpoint called");
        Vector3 localAxis = transform.InverseTransformDirection(worldAxis);
        // Debug.Log($"passed world axis: {worldAxis}, converted to: {localAxis}");
        int idx = AxisManager.GetAxisIndex(localAxis);
        if (walkPoints[idx] == Vector3.zero) {
            // Debug.LogWarning($"{gameObject.name}: walkPoint[{idx}] is zero!");
        }
        
        if (idx >= 0)
            if (walkPoints[idx] == Vector3.zero)
            {
                // Debug.Log($"cannot find walkpoint in axis {idx}, {gameObject}");
            }
            else return walkPoints[idx];
        else
        {
            Debug.LogWarning($"{gameObject}: idx < 0");
        }
        ; 
        return default;
    }

    /*
        Return two walkpoint as starting and ending point
    */ 
    public bool ConnectWalkPoints(Walkable neighbor, Vector3 axis, out (Vector3, Vector3) edge) {
        if (walkPoints == null || neighbor.walkPoints == null) {
            edge = default;
            return false;
        }

        
        int idx = AxisManager.GetAxisIndex(axis);
        if (idx >= 0) {
            if (walkPoints[idx] != Vector3.zero && neighbor.walkPoints[idx] != Vector3.zero) {
                Vector3 startWalkPoint = walkPoints[idx];
                Vector3 endWalkPoint = neighbor.walkPoints[idx];

                edge = (startWalkPoint, endWalkPoint);
                return true;
            }
        }

        edge = default; 
        return false;
    }

    public void Clear() {
        if (adjacentCubes == null || adjacentCubes.Length != 6) {
            adjacentCubes = new Walkable[6];
        }
        if (walkPoints == null || walkPoints.Length != 6) {
            walkPoints = new Vector3[6];
        }
        
        for (int i = 0; i < 6; i++) {
            walkPoints[i] = Vector3.zero;
            adjacentCubes[i] = null;
        }
    }

    /*
        Draw gizmos
    */
    private void OnDrawGizmos()
    {
        if (player == null) return;
        // Draw Walk Point Gizmo
        // should use world axis
        foreach (Vector3 ax in localAxes)
        {
            if (ax == transform.right || ax == -transform.right) Gizmos.color = new Color32(255, 86, 74, 255);
            else if (ax == transform.up || ax == -transform.up) Gizmos.color = new Color32(109, 189, 57, 255);
            else if (ax == transform.forward || ax == -transform.forward) Gizmos.color = new Color32(67, 152, 217, 255);

            int idx = AxisManager.GetAxisIndex(ax);
            if (idx < 0) { Debug.LogWarning("idx< 0"); return; }
            ;

            if (walkPoints[idx] != Vector3.zero)
            {
                Gizmos.DrawSphere(walkPoints[idx], .1f);
            }
            if (player.currentPoint != Vector3.zero)
            {
                Gizmos.color = Color.white;
                Gizmos.DrawSphere(player.currentPoint, .2f);
            }



            // Draw Edge Gizmo between two adjacent walkpoints
            foreach (Walkable neighbor in adjacentCubes)
            {
                (Vector3 start, Vector3 end) edge;

                try
                {
                    ConnectWalkPoints(neighbor, ax, out edge);
                    Gizmos.DrawLine(edge.start, edge.end);
                }
                catch (NullReferenceException)
                {

                }
            }
        }

        if (player.currentCube != null)
        {
            Gizmos.color = new Color(0, 1, 0, 0.1f);
            Gizmos.DrawCube(PlayerController.instance.currentCube.transform.position, Vector3.one);
        }

        


        // DRAW TARGETCUBE GIZMO
        if (mover.target.cube != null)
        {
            Gizmos.color = new Color(0.8f, 0.7f, 1f, 0.1f);
            Gizmos.DrawCube(mover.target.cube.transform.position, Vector3.one);
        }
        
    }
}