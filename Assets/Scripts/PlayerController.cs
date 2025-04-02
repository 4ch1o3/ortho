using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class PlayerController : MonoBehaviour {

    public List<Vector3> shortestPath = new List<Vector3>();
    List<Vector3> path = new List<Vector3>();
    public int dist = 0;
    
    public List<Vector3> visited = new List<Vector3>();
    Dictionary<Vector3, Vector3> predecessor = new Dictionary<Vector3, Vector3>();
    // Transform targetTransform;
    public Walkable targetCube;
    public Vector3 targetWalkpoint;
    public Walkable currentCube;
    Vector3 currentAxis;
    public Vector3 currentWalkpoint;

    void Awake()
    {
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
                    
                    // MovePlayer();
                }
            }
        }
    }

    // testing method
    // void MovePlayer() {
    //     // transform.position = targetWalkpoint;
    //     foreach (Vector3 node in shortestPath) {
    //         transform.position = node;
    //     }
    // }

    /*
        Set Player's current position by world position
    */
    public void RayCastDown() {
        // Ray playerRay = new Ray(transform.position, -transform.up);
        Vector3 playerRayStart = transform.position + 0.1f * transform.up;
        Vector3 playerRayDirection = -transform.up;
        Vector3 currentPos = transform.position;

        // Debug.DrawRay(playerRayStart, playerRayDirection);

        RaycastHit playerHit;


        if (Physics.Raycast(playerRayStart, playerRayDirection, out playerHit)) {
            currentCube = playerHit.transform.GetComponent<Walkable>();

            if (currentCube != null) {
                currentAxis = currentCube.transform.InverseTransformDirection(currentPos - currentCube.transform.position) * 2;
                // currentAxis = (currentPos - currentCube.transform.position) * 2;

                if (!currentCube.GetWalkPoint(currentAxis, out currentWalkpoint)) {
                    currentWalkpoint = new Vector3 (0f, 0.5f, 0f);
                }
                
                else {
                    Debug.Log("current walkpoint:" + currentWalkpoint);
                }
            }

        }
    }

    // TODO: make bfs method with Vector3 params since it needs to search walkpoint not cube.
    int Bfs(Vector3 start, Vector3 target)  
    {
        Debug.Log("currentWalkpoint is set to " + currentWalkpoint);
        Debug.Log("start walkpoint at: " + start);
        Debug.Log("target Walkpoint at:" + target);

        visited.Clear();
        predecessor.Clear();
        shortestPath.Clear();

        Vector3 point; // temp value
        Queue<(Vector3, int)> q = new Queue<(Vector3, int)>(); // position, distance

        q.Enqueue((start, 0));
        visited.Add(start);

        while (q.Count != 0) {
            Debug.Log("queue has " + q.Count + " elements at the beginning of iteration");
            (point, dist) = q.Dequeue();
            Debug.Log("poped point: " + point + " distance: " + dist);

            if (point == target) {
                Debug.Log($"arrived at target {target}");
                shortestPath = BacktracePath();
                
                return dist;
            }

            // problem: currentCube is not upadating
            foreach (Walkable adj in currentCube.adjacentCubes) {
                Debug.Log($"now checking adjacent cube of {currentCube}: " + adj.name);

                Vector3 adjPoint;
                (Vector3, Vector3) edge;
                
                Debug.Log("current axis: " + currentAxis);
                if (adj.GetWalkPoint(currentAxis, out adjPoint)) {
                    Debug.Log($"{adj} has walkpoint at {adjPoint}");
                    
                    if (!visited.Contains(adjPoint)) {
                        Debug.Log($"{adjPoint} was not in the queue");

                        q.Enqueue((adjPoint, dist + 1));
                        Debug.Log($"pushed {adjPoint} to queue");
                        visited.Add(adjPoint);
                        Debug.Log("pushed to visited, check: " + visited.First());
                        predecessor.TryAdd(adjPoint, currentWalkpoint);
                        Debug.Log($"try adding {adjPoint} and {currentWalkpoint} to predecessor result: {predecessor.TryAdd(adjPoint, currentWalkpoint)}");

                        // wrong. ConnectWalkpoints works with common axis, and receive "Walkable"
                        // Vector3 direction = currentWalkpoint - adjPoint;
                        
                        
                        // if (currentCube.ConnectWalkPoints(adj, currentAxis, out edge)) {
                            // Debug.Log($"0: {edge.Item1}, 1: {edge.Item2}");
                            // shortestPath.Add(adjPoint);
                        // }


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