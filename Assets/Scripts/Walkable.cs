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



    void Awake()
    {
        // SetLocalAxes();
        // foreach (Vector3 ax in localAxes) {
        //     SetWalkPoint(ax);
        // }
        for (int i = 0; i < 6; i++)
        {
            // Debug.Log($"idx: {i}, localAxes[idx]: {localAxes[i]}");
            SetWalkPoint(localAxes[i]);
        }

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

    // void SetLocalAxes() {
    //     localAxes.Clear();
    //     Vector3 x = transform.right;
    //     Vector3 neg_x = -transform.right;
    //     Vector3 y = transform.up;
    //     Vector3 neg_y = -transform.up;
    //     Vector3 z = transform.forward;
    //     Vector3 neg_z = -transform.forward;

    //     localAxes.Add(x);
    //     localAxes.Add(neg_x);
    //     localAxes.Add(y);
    //     localAxes.Add(neg_y);
    //     localAxes.Add(z);
    //     localAxes.Add(neg_z);
    // }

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

            int idx = GameManager.GetAxisIndex(localAxis);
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
    private void SetWalkPoint(Vector3 localAxis) {
        Vector3 worldAxis = transform.TransformDirection(localAxis);
        Vector3 currentPos = transform.position;
        Vector3 pointPos;
        
        pointPos = currentPos + worldAxis * walkPointOffset;
        
        if (!IsConnected(localAxis)) {
            // walkPoints.TryAdd(localAxis, pointPos);
            int idx = GameManager.GetAxisIndex(localAxis);
            if (idx >= 0)
                // Debug.Log($"gameObject: {gameObject.name} adding point idx: {idx}");
                walkPoints[idx] = pointPos;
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
        int idx = GameManager.GetAxisIndex(localAxis);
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

        
        int idx = GameManager.GetAxisIndex(axis);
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

    void Clear() {
        // Debug.Log($"adjacentCubes length: {adjacentCubes?.Length ?? 0}");
        // Debug.Log($"walkPoints length: {walkPoints?.Length ?? 0}");
        if (adjacentCubes == null || adjacentCubes.Length != 6) {
        adjacentCubes = new Walkable[6];
    }
    if (walkPoints == null || walkPoints.Length != 6) {
        walkPoints = new Vector3[6];
    }
        // walkPoints.Clear();
        // adjacentCubes.Clear();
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
        // Draw Walk Point Gizmo
        // should use world axis
        foreach (Vector3 ax in localAxes)
        {
            if (ax == transform.right || ax == -transform.right) Gizmos.color = new Color32(255, 86, 74, 255);
            else if (ax == transform.up || ax == -transform.up) Gizmos.color = new Color32(109, 189, 57, 255);
            else if (ax == transform.forward || ax == -transform.forward) Gizmos.color = new Color32(67, 152, 217, 255);

            int idx = GameManager.GetAxisIndex(ax);
            if (idx < 0) { Debug.LogWarning("idx< 0"); return; }
            ;

            if (walkPoints[idx] != Vector3.zero)
            {
                Gizmos.DrawSphere(walkPoints[idx], .1f);
            }
            if (PlayerController.currentWalkpoint != Vector3.zero)
            {
                Gizmos.color = Color.white;
                Gizmos.DrawSphere(PlayerController.currentWalkpoint, .2f);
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

        if (PlayerController.currentCube != null)
        {
            Gizmos.color = new Color(0, 1, 0, 0.1f);
            Gizmos.DrawCube(PlayerController.currentCube.transform.position, Vector3.one);
        }

        // for (int i = 0; i < 6; i++) {
        //     var detected = PlayerController.detectedCube[i];

        //     if (detected != null && detected != PlayerController.currentCube)
        //     {
        //         Gizmos.color = new Color(1, 0.7f, 0, 0.1f);
        //         Gizmos.DrawCube(detected.transform.position, Vector3.one);

        //         Gizmos.color = Color.red;
        //         Gizmos.DrawLine(detected.transform.position, detected.transform.position + PlayerController.detectedAxis[i]);
        //     }

        // }

        if (PlayerController.targetCube != null)
        {
            Gizmos.color = new Color(0.8f, 0.7f, 1f, 0.1f);
            Gizmos.DrawCube(PlayerController.targetCube.transform.position, Vector3.one);
        }
        
    }
}