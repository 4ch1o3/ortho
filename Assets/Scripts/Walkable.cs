using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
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

    [Header("Adjecent Nodes")]
    public List<Walkable> adjecentNodes = new List<Walkable>();


    void Start()
    {
        makeLink();    
    }
    public Vector3? GetWalkPoint(Vector3? axis) {
        Vector3 currentPos = transform.position;
        Vector3 pointPos;

        
        pointPos = currentPos + (Vector3) axis * walkPointOffset;
        if (isConnected((Vector3) axis)) return null;
        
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
    private bool isConnected(Vector3 axis) {
        RaycastHit hit;
        Vector3 currentpos = transform.position;

        if (Physics.Raycast(currentpos, axis, out hit)) {
            return true;
        }
        return false;
    }


    // TODO: draw line between adjecent nodes
    private void makeLink() {
        Vector3 currentPos = transform.position;
        Collider[] hitCollider;
        hitCollider = Physics.OverlapSphere(currentPos, walkPointOffset);
        
        if (hitCollider != null) {
            foreach (Collider hit in hitCollider) {
                if (hit.name == gameObject.name) {
                    continue;
                }
                else {
                    adjecentNodes.Add(hit.GetComponent<Walkable>());
                    // does it save GameObject itself?
                }
                // Debug.Log("object: " + gameObject.name + ", hit collider: " + hit.name);
                // Debug.Log("adjecent node: " + adjecentNodes.First<Walkable>());
            }
        }

        foreach (Walkable node in adjecentNodes) {
            Vector3 nodePos = node.transform.position;
            // Gizmos.DrawLine((Vector3) GetWalkPoint(currentPos), (Vector3) GetWalkPoint(nodePos));
        }
    }

}