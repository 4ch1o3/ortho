using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.Animations;

public class PlayerController : MonoBehaviour {

    public List<Vector3> shortestPath = new List<Vector3>();
    List<Vector3> path = new List<Vector3>();
    public int dist = 0;
    
    public List<Walkable> visited = new List<Walkable>();
    
    // point, predecessor of the point
    Dictionary<Vector3, Vector3> predecessor = new Dictionary<Vector3, Vector3>();
    // Transform targetTransform;
    public Walkable targetCube;
    public Vector3 targetWalkpoint;
    public Walkable currentCube;
    public Vector3 currentAxis;
    public Vector3 currentWalkpoint;
    List<Vector3> axes = new List<Vector3>();

    public float moveSpeed = 2f;
    private bool isMoving = false;

    void Awake()
    {
        Clear();
        // RayCastDown();
        SetAxes();

        foreach (Vector3 ax in axes) {
            RayCastByAxis(ax);
        }
    }
    void SetAxes() {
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

    void Update()
    {
        // RayCastDown();
        foreach (Vector3 ax in axes) {
            RayCastByAxis(ax);
        }

        // TODO: make player as child of cube only when player is not allowed to move (rotating structure)
        if (currentCube != null) {
            transform.parent = currentCube.transform;
        }

        if (Input.GetMouseButtonDown(0) && !isMoving) {
            Debug.Log("click detected");
            Ray mouseRay = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit mouseHit;

            if (Physics.Raycast(mouseRay, out mouseHit)) {
                // Walkable exists on the position of mouse
                if (mouseHit.transform.GetComponent<Walkable>() != null) {
                    targetCube = mouseHit.transform.GetComponent<Walkable>();

                    Vector3 targetAxis;

                    targetAxis = mouseHit.normal;
                    targetCube.GetWalkPoint(targetAxis, out targetWalkpoint);
                    
                    RotateToAxis(currentAxis);
                    Bfs(currentCube, targetCube, targetAxis);
                    Debug.Log(dist);
                    StartCoroutine(MovePlayer());
                }
            }
        }
    }

    public Vector3 GetCurrentWalkpoint() {
        return currentWalkpoint;
    }

    /*
        Set Player's current position by world position
    */
    public void RayCastDown() {
        // Ray playerRay = new Ray(transform.position, -transform.up);
        Vector3 playerRayStart = transform.position + 0.1f * transform.up;
        Vector3 playerRayDirection = -transform.up;
        Vector3 currentPos = transform.position;

        RaycastHit playerHit;

        if (Physics.Raycast(playerRayStart, playerRayDirection, out playerHit)) {
            currentCube = playerHit.transform.GetComponent<Walkable>();
            
            if (currentCube != null) {
                currentAxis = currentCube.transform.InverseTransformDirection(currentPos - currentCube.transform.position) * 2;

                if (!currentCube.GetWalkPoint(currentAxis, out currentWalkpoint)) {
                    currentWalkpoint = new Vector3 (0f, currentCube.walkPointOffset, 0f);
                }
            }
        }
    }

    /*
        Find cube by player's world position, and set player's current position and axis
    */
    public void RayCastByAxis(Vector3 axis) {
        // Ray playerRay = new Ray(transform.position, -transform.up);
        Vector3 playerRayStart = transform.position + 0.1f * axis;
        Vector3 playerRayDirection = -axis;
        Vector3 currentPos = transform.position;

        RaycastHit playerHit;
        Ray playerRay = new Ray(playerRayStart, playerRayDirection);

        if (Physics.Raycast(playerRay, out playerHit, 0.5f)) {
            Walkable hitCube = playerHit.transform.GetComponent<Walkable>();
            // Debug.Log(hitCube);

            if (hitCube != null) {
                Vector3 hitAxis = hitCube.transform.InverseTransformDirection(currentPos - hitCube.transform.position) * 2;
                Vector3 hitWalkpoint;

                if (!hitCube.GetWalkPoint(hitAxis, out hitWalkpoint)) {
                    hitWalkpoint = hitAxis * hitCube.walkPointOffset;
                }

                currentCube = hitCube;
                currentAxis = hitAxis;
                currentWalkpoint = hitWalkpoint;

            }
        }
    }

    /*
        Rotate player to have cube at direction of -up of player
    */
    public void RotateToAxis(Vector3 axis) {
        Quaternion targetRotation = Quaternion.FromToRotation(transform.up, axis);
        transform.rotation = targetRotation;
    }

    /*
        Pathfinding with BFS
    */
    int Bfs(Walkable startCube, Walkable targetCube, Vector3 axis)  
    {
        // initialize
        Vector3 startPoint; // should be the same as current point
        Vector3 targetPoint;

        Debug.Log($"given axis is {axis}");
        axis = transform.InverseTransformDirection(axis);
        Debug.Log($"modified axis is {axis}");
        targetCube.GetWalkPoint(axis, out targetPoint);
        startCube.GetWalkPoint(axis, out startPoint);
        dist = 0;

        if (targetPoint == null || startPoint == null || startPoint != currentWalkpoint) {
            Debug.Log($"startpoint: {startPoint}, currentWalkpoint: {currentWalkpoint}");
            return dist;
        }
        // DEBUG PRINT
        // Debug.Log("currentWalkpoint is set to " + currentWalkpoint);
        // Debug.Log("start walkpoint at: " + startPoint);
        // Debug.Log("target Walkpoint at:" + targetPoint);
        // Debug.Log("axis is: " + axis);

        Queue<(Walkable, Vector3, int)> q = new Queue<(Walkable, Vector3, int)>(); // position, axis, distance

        q.Enqueue((startCube, axis, 0));
        visited.Add(startCube);

        while (q.Count != 0) {
            Walkable node;
            (node, axis, dist) = q.Dequeue();
 
            Vector3 point;
            node.GetWalkPoint(axis, out point);

            if (point == targetPoint) {
                // Debug.Log($"arrived at target {targetCube}, {targetPoint}. Stopping search");
                Backtrace();
                return dist;
            }

            foreach (Walkable adj in node.adjacentCubes) {
                Vector3 adjPoint;
                
                if (adj.GetWalkPoint(currentAxis, out adjPoint)) {
                    if (!visited.Contains(adj)) {
                        q.Enqueue((adj, axis, dist + 1));
                        visited.Add(adj);
                        predecessor.TryAdd(adjPoint, point);
                    }
                }
                else {
                    // Debug.Log("no walkpoint");
                    // UnityEditor.EditorApplication.isPlaying = false;
                }
            }
        }

        // default
        return dist;
    }

    void Backtrace() {
        Vector3 current = targetWalkpoint;

        while (predecessor.ContainsKey(current))
        {
            shortestPath.Add(current);
            current = predecessor[current];
        }

        shortestPath.Add(current);
        shortestPath.Reverse();

        foreach (Vector3 point in shortestPath)
        {
            // Debug.Log(point);
        }
    }

    IEnumerator MovePlayer() {
        isMoving = true;
        foreach (Vector3 point in shortestPath) {
            // transform.position = point;
            while (Vector3.Distance(transform.position, point) > 0.01f) {
                transform.position = Vector3.MoveTowards(transform.position, point, Time.deltaTime * moveSpeed * 10);
                currentWalkpoint = point;
                yield return null;
            }
        }
        isMoving = false;
        Clear();
    }

    void Clear() {
        visited.Clear();
        predecessor.Clear();
        shortestPath.Clear();
    }
}