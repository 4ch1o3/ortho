using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour {

    List<Vector3> path = new List<Vector3>();
    int dist = 0;
    Dictionary<Walkable, Walkable> predecessor = new Dictionary<Walkable, Walkable>();
    Walkable target;
    Walkable current;

    void Start()
    {
        RayCastDown();
    }

    void Update()
    {
        RayCastDown();

        if (current != null) {
            transform.parent = current.transform;
        }
    }

    public void RayCastDown() {
        Ray playerRay = new Ray(transform.GetChild(0).position, -transform.up);
        RaycastHit playerHit;

        if (Physics.Raycast(playerRay, out playerHit)) {
            if (playerHit.transform.GetComponent<Walkable>() != null) {
                current = playerHit.transform.GetComponent<Walkable>();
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
                        path.Add(edge.Item1);
                        path.Add(edge.Item2);
                    }
                }
            }
        }

        // path not found
        shortestPath = null;
        return -1;
    }

    List<Walkable> BacktrackPath(Walkable start, Walkable end, Dictionary<Walkable, Walkable> predecessor) {
        List<Walkable> path = new List<Walkable>();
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