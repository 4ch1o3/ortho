using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using System.Drawing;
using TMPro;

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
    private Walkable currentCube;
    Vector3 currentAxis;
    private Vector3 currentWalkpoint;

    public float moveSpeed = 2f;
    private bool isMoving = false;

    void Awake()
    {
        Clear();
        RayCastDown();
    }

    void Update()
    {
        // TODO: clear
        RayCastDown();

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
                    // Debug.Log(targetWalkpoint); // confirmed
                    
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
    // TODO: consider rotation of the platform.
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
                
                // else {
                    // Debug.Log("current walkpoint:" + currentWalkpoint);
                // }
            }

        }
    }

    int Bfs(Walkable startCube, Walkable targetCube, Vector3 axis)  
    {
        // initialize
        Vector3 startPoint; // should be the same as current point
        Vector3 targetPoint;

        targetCube.GetWalkPoint(axis, out targetPoint);
        startCube.GetWalkPoint(axis, out startPoint);
        dist = 0;

        if (targetPoint == null || startPoint == null || startPoint != currentWalkpoint)
            return dist;
        
        // DEBUG PRINT
        Debug.Log("currentWalkpoint is set to " + currentWalkpoint);
        Debug.Log("start walkpoint at: " + startPoint);
        Debug.Log("target Walkpoint at:" + targetPoint);
        Debug.Log("axis is: " + axis);

        Queue<(Walkable, Vector3, int)> q = new Queue<(Walkable, Vector3, int)>(); // position, axis, distance

        q.Enqueue((startCube, axis, 0));
        visited.Add(startCube);

        while (q.Count != 0) {
            Walkable node;
            (node, axis, dist) = q.Dequeue();
 
            Vector3 point;
            node.GetWalkPoint(axis, out point);

            if (point == targetPoint) {
                Debug.Log($"arrived at target {targetCube}, {targetPoint}. Stopping search");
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
                    Debug.Log("no walkpoint");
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
            Debug.Log(point);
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