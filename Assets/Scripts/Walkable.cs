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


    public Vector3 GetWalkPoint(Vector3 axis) {
        Vector3 currentPos = transform.position;
        Vector3 pointPos;

        pointPos = currentPos + axis * walkPointOffset;
        // TODO: conditional return by detecting any objects connected to reference object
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
        Gizmos.DrawSphere(GetWalkPoint(x), .1f);
        Gizmos.DrawSphere(GetWalkPoint(neg_x), .1f);

        Gizmos.color = Color.green;
        Gizmos.DrawSphere(GetWalkPoint(y), .1f);
        Gizmos.DrawSphere(GetWalkPoint(neg_y), .1f);

        Gizmos.color = Color.blue;
        Gizmos.DrawSphere(GetWalkPoint(z), .1f);
        Gizmos.DrawSphere(GetWalkPoint(neg_z), .1f);
    }
}
