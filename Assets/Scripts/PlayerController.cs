using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UIElements;
using UnityEditor.PackageManager.Requests;

public class PlayerController : MonoBehaviour {

    List<Walkable> path = new List<Walkable>();
    int dist = 0;
    Dictionary<Walkable, Walkable> predecessor = new Dictionary<Walkable, Walkable>();
    // Transform targetTransform;
    public Walkable targetCube;
    public Vector3 targetWalkpoint;
    Transform current;

    void Start()
    {
        RayCastDown();
    }

    void Update()
    {
        // TODO: clear
        RayCastDown();

        if (current != null) {
            transform.parent = current.transform;
        }

        if (Input.GetMouseButtonDown(0)) {
            Ray mouseRay = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit mouseHit;

            if (Physics.Raycast(mouseRay, out mouseHit)) {
                // Walkable exists on the position of mouse
                if (mouseHit.transform.GetComponent<Walkable>() != null) {
                    targetCube = mouseHit.transform.GetComponent<Walkable>();

                    Vector3 targetAxis;

                    targetAxis = -mouseHit.normal;
                    targetCube.GetWalkPoint(targetAxis, out targetWalkpoint);
                    Debug.Log(targetWalkpoint);
                }
            }
        }
    }

    public void RayCastDown() {
        Ray playerRay = new Ray(transform.GetChild(0).position, -transform.up);
        RaycastHit playerHit;

        if (Physics.Raycast(playerRay, out playerHit)) {
            if (playerHit.transform.GetComponent<Walkable>() != null) {
                Walkable currentCube = playerHit.transform.GetComponent<Walkable>();
                // current.position = currentCube.GetWalkPoint(transform.position - currentCube.transform.position);
            }
        }
    }

    int Bfs(Walkable start, Walkable target, out List<Walkable> shortestPath) {
        Vector3 currentPos = new Vector3();
        Walkable cube;
        Queue<(Walkable, int)> q = new Queue<(Walkable, int)>();
        
        q.Enqueue((start, 0));
        start.hasVisited = true;
        
        while (q.Count != 0) { // !q.empty() 
            (cube, dist) = q.Dequeue();
            currentPos = cube.transform.position;

            if (cube == target) {
                shortestPath = BacktrackPath(start, target, predecessor);
                return dist;
            }

            foreach (Walkable adj in cube.adjacentCubes) {
                if (!adj.hasVisited) {
                    q.Enqueue((adj, dist + 1));
                    adj.hasVisited = true; // TODO: need to make false again before using in other process
                    predecessor[adj] = cube;

                    if (cube.ConnectWalkPoints(adj, adj.transform.position - cube.transform.position, out (Vector3, Vector3) edge)) {
                        // path.Add();
                        Debug.Log($"{edge.Item1}, {edge.Item2}"); // start, end

                    }
                }
            }
        }

        // path not found
        shortestPath = null;
        return -1;
    }

    List<Walkable> BacktrackPath(Walkable start, Walkable end, Dictionary<Walkable, Walkable> predecessor) {
        // List<Walkable> path = new List<Walkable>();
        Walkable current = end;

        while (current != start) {
            path.Add(current);
            if (!predecessor.ContainsKey(current)) return new List<Walkable>(); // empty list
            current = predecessor[current];
        }

        path.Add(start);
        path.Reverse();
        return path;
    }
}