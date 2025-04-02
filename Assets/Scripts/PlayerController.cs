using UnityEngine;
using System.Collections.Generic;

public class PlayerController : MonoBehaviour {

    List<Vector3> shortestPath = new List<Vector3>();
    List<Vector3> path = new List<Vector3>();
    int dist = 0;
    
    List<Vector3> visited = new List<Vector3>();
    Dictionary<Vector3, Vector3> predecessor = new Dictionary<Vector3, Vector3>();
    // Transform targetTransform;
    public Walkable targetCube;
    public Vector3 targetWalkpoint;
    public Walkable currentCube;
    Vector3 currentAxis;
    public Vector3 currentWalkpoint = new Vector3 (0, 0.5f, 0);

    void Start()
    {
        RayCastDown();
    }

    void Update()
    {
        // TODO: clear
        RayCastDown();

        // TODO: make player as child of cube only when player is not allowed to move (rotating structure)
        // if (currentCube != null) {
        //     transform.parent = currentCube.transform;
        // }

        if (Input.GetMouseButtonDown(0)) {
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
                    
                    Bfs(currentWalkpoint, targetWalkpoint);
                    
                    MovePlayer();
                }
            }
        }
    }

    // testing method
    void MovePlayer() {
        // transform.position = targetWalkpoint;
        foreach (Vector3 node in shortestPath) {
            transform.position = node;
        }
    }

    /*
        Set Player's current position by world position
    */
    public void RayCastDown() {
        // Ray playerRay = new Ray(transform.position, -transform.up);
        Vector3 currentPos = transform.position + 0.1f * transform.up;
        Vector3 playerRayDirection = -transform.up;

        Debug.DrawRay(currentPos, playerRayDirection);

        RaycastHit playerHit;

        if (Physics.Raycast(currentPos, playerRayDirection, out playerHit)) {
            if (playerHit.transform.GetComponent<Walkable>() != null) {
                currentCube = playerHit.transform.GetComponent<Walkable>();

                currentAxis = (currentPos - currentCube.transform.position) * 2;
                currentCube.GetWalkPoint(currentAxis, out currentWalkpoint);
                Debug.Log(
                currentCube.GetWalkPoint(currentAxis, out currentWalkpoint));
            }
        }
        else Debug.Log("no hit detected");
    }

    // TODO: make bfs method with Vector3 params since it needs to search walkpoint not cube.
    int Bfs(Vector3 start, Vector3 target)
    {
        visited.Clear();
        predecessor.Clear();
        shortestPath.Clear();

        Debug.Log($"bfs called, current: {currentWalkpoint}, target: {targetWalkpoint}");
        Vector3 point;
        Queue<(Vector3, int)> q = new Queue<(Vector3, int)>(); // position, distance

        q.Enqueue((start, 0));
        visited.Add(start);

        while (q.Count != 0) {
            (point, dist) = q.Dequeue();

            if (point == target) {
                Debug.Log("2");
                shortestPath = BacktracePath();
                return dist;
            }

            Debug.Log($"adjacents: {currentCube.adjacentCubes.Count}");
            foreach (Walkable adj in currentCube.adjacentCubes) {
                Vector3 adjPoint;
                (Vector3, Vector3) edge;
                
                Debug.Log("current axis: " + currentAxis);
                if (adj.GetWalkPoint(currentAxis, out adjPoint)) {
                    
                    if (!visited.Contains(adjPoint)) {
                        Debug.Log("not visited yet");

                        q.Enqueue((adjPoint, dist + 1));
                        visited.Add(adjPoint);
                        predecessor.TryAdd(adjPoint, currentWalkpoint);

                        Vector3 direction = currentWalkpoint - adjPoint;
                        if (currentCube.ConnectWalkPoints(adj, direction, out edge)) {
                            Debug.Log($"0: {edge.Item1}, 1: {edge.Item2}");
                            shortestPath.Add(adjPoint);
                        }

                    }
                }
                else {
                    Debug.Log("no walkpoint");
                    UnityEditor.EditorApplication.isPlaying = false;
                }
            }
        }

        // if path not found
        shortestPath = null;
        return -1;
        
    }

    // TODO: make backtrace method with Vector3 params since it needs to build path with walkpoints not cubes.
    // return type would be List<Vector3> or List<Vector3, Vector3>
    List<Vector3> BacktracePath() {
        Debug.Log("backtrace called");
        List<Vector3> path = new List<Vector3>();
        Vector3 step = targetWalkpoint;

        while (predecessor.ContainsKey(step)) {
            path.Add(step);
            step = predecessor[step];
        }

        path.Reverse();
        return path;
    }
}