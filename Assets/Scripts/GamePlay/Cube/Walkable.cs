#if UNITY_EDITOR
using System.Drawing;
using Unity.VisualScripting;
using UnityEditor;
#endif

using UnityEngine;

public class Walkable : MonoBehaviour
{
    public Walkpoint[] points = new Walkpoint[6];
    Vector3[] localAxes = new Vector3[6];
    public Walkable[] adjacentCubes = new Walkable[6];
    public bool isFixed = false;

    float pointOffset = 0.5f; // half of one side of the cube; which is always 1

    // PlayerController player;
    // PlayerMover mover;


    void Awake()
    {
        // SET LOCAL AXES
        SetAxes();

        // SET INITIAL POINTS
        SetPoint();

        // FIND PLAYER AND MOVER
        // player = FindAnyObjectByType<PlayerController>();
        // mover = FindAnyObjectByType<PlayerMover>();
    }

    void Start()
    {
        if (GetComponentInParent<Platform>().isFixed)
        {
            isFixed = true;
        }

        DetectCubes();
        UpdatePoint();
    }

    void Update()
    {
        if (EditorApplication.isPlaying)
        {
            SceneView.RepaintAll();
        }

        foreach (Walkpoint p in points)
        {
            p.UpdateWorldPos(); // update WORLD position every frame
        }

        if (isFixed)
        {
            DetectCubes();
            UpdatePoint();
        }
    }

    void SetAxes() {
        localAxes[0] = Vector3.right;
        localAxes[1] = -Vector3.right;
        localAxes[2] = Vector3.up;
        localAxes[3] = -Vector3.up;
        localAxes[4] = Vector3.forward;
        localAxes[5] = -Vector3.forward;
    }

    void SetPoint()
    {
        // SETUP INITIAL WALKPOINTS ARRAY WITH LOCAL DIRECTION
        for (int i = 0; i < 6; i++)
        {
            points[i] = new Walkpoint(this);
            points[i].isEnabled = true;
            points[i].localPosition = AxisManager.GetAxisByIndex(i);
        }
    }


    /// <summary>
    /// Enable or disable by physically adjancent cubes.
    /// This should be called once right after rotation of the parent platform.
    /// </summary>
    public void UpdatePoint()
    {
        bool[] detected = DetectCubes();

        for (int i = 0; i < 6; i++)
        {
            // print($"{gameObject}: detected {i}: {detected[i]}");
            points[i].isEnabled = !detected[i];
        }
        ValidatePoints();
    }

    void ValidatePoints()
    {
        for (int i = 0; i < 6; i++)
        {
            if (adjacentCubes[i] && points[i].isEnabled)
            {
                // EditorApplication.isPaused = true;
                points[i].isEnabled = false;
            }
            else if (!adjacentCubes[i] && !points[i].isEnabled)
            {
                // EditorApplication.isPaused = true;
                points[i].isEnabled = true;
            }
            else
            {
                continue;
            }
        }
        if (isFixed)
        {
            for (int i = 0; i < 6; i++)
            {
                if (i == 2) continue;
                points[i].isEnabled = false;
            }
        }
    }

    bool[] DetectCubes() // before: isConnected
    {
        // DETECT PHYSICALLY ADJACENT WALKABLE AT 6 DIRECTIONS
        // USE RAYCAST
        // CLEAR UP POINTS
        bool[] detected = { false, false, false, false, false, false }; // no detection
        ClearAdjacent();

        for (int i = 0; i < 6; i++)
        {
            Vector3 currentPos = transform.position;
            // LOCAL AXES DOESN'T CHANGE ITS VALUE, SO NEED TO CONVERT INTO WORLD SPACE.
            // RAY CASTS TO THE DIRECTION IN WORLD SPACE
            Vector3 rayDirection = transform.TransformDirection(localAxes[i]);
            // Vector3 rayDirection = localAxes[i];
            // Debug.Log($"[Walkable] {gameObject.name} {i}th: Raydirection {rayDirection}, {localAxes[i]}");

            bool rayHit = Physics.Raycast(currentPos, rayDirection, out RaycastHit hit, pointOffset * 1.2f);
            if (rayHit)
            {
                bool isWalkable = hit.collider.GetComponent<Walkable>() != null;
                
                if (isWalkable)
                {
                    detected[i] = true;
                    
                    adjacentCubes[i] = hit.collider.GetComponent<Walkable>() != this ? hit.collider.GetComponent<Walkable>() : null;
                }
            }
            else
            {
                continue;
            }
        }

        return detected;
    }
    public Walkpoint GetPoint(Vector3 localPosition)
    {
        int idx = AxisManager.GetAxisIndex(localPosition);
        if (points[idx].isEnabled)
        {
            return points[idx];
        }
        else
        {
            return null;
        } 
    }

    public void ClearAdjacent()
    {
        for (int i = 0; i < 6; i++)
        {
            adjacentCubes[i] = null;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("CubeDeadzone") && isFixed)
        {
            Destroy(gameObject.GetComponentInParent<Platform>().gameObject);
            return;
        }

        if (other.gameObject.CompareTag("PastDeadzone"))
        {
            Destroy(transform.parent.gameObject);
            return;
        }
    }

    void OnDrawGizmos()
    {
        // DRAW GIZMO ONLY WHEN PLAYING
        if (!EditorApplication.isPlaying) return;

        // DRAW ENABLED WALKPOINTS
        for (int i = 0; i < 6; i++)
        {
            Vector3 localDirection = localAxes[i];
            Vector3 worldDirection = transform.TransformDirection(localDirection);
                    
            if (points[i] == null || !points[i].isEnabled) continue;
            // WORLD POSITION
            Vector3 gizmoPos = points[i].worldPosition;

            if (Vector3.Dot(points[i].localPosition, new Vector3(1, 0, 0)) > 0.99f || Vector3.Dot(points[i].localPosition, new Vector3(-1, 0, 0)) > 0.99f) Gizmos.color = new Color32(255, 86, 74, 255); // x, r
            else if (Vector3.Dot(points[i].localPosition, new Vector3(0, 1, 0)) > 0.99f || Vector3.Dot(points[i].localPosition, new Vector3(0, -1, 0)) > 0.99f) Gizmos.color = new Color32(109, 189, 57, 255); // y, b
            else if (Vector3.Dot(points[i].localPosition, new Vector3(0, 0, 1)) > 0.99f || Vector3.Dot(points[i].localPosition, new Vector3(0, 0, -1)) > 0.99f) Gizmos.color = new Color32(67, 152, 217, 255); // z, b

            Gizmos.DrawSphere(gizmoPos, .1f);
        }

        foreach (var adj in adjacentCubes)
        {
            if (!adj) continue;
            for(int i = 0; i < 6; i++)
            {
                if (points[i] != null && adj.points[i] != null && points[i].isEnabled && adj.points[i].isEnabled && Vector3.Dot(transform.TransformDirection(points[i].localPosition), adj.transform.TransformDirection(adj.points[i].localPosition)) > 0.99f)
                {
                    // if (i == 0 || i == 1) Gizmos.color = new Color32(255, 86, 74, 255); // x, r
                    // else if (i == 2 || i == 3) Gizmos.color = new Color32(109, 189, 57, 255); // y, b
                    // else if (i == 4 || i == 5) Gizmos.color = new Color32(67, 152, 217, 255); // z, b
                    
                    Gizmos.DrawLine(points[i].worldPosition, adj.points[i].worldPosition);
                }
            }
        }           
        // DRAW RAY

    }
}