using UnityEngine;
using System.Collections.Generic;

public class PlayerController : MonoBehaviour {

    List<bool> visited = new List<bool>();
    List<Walkable> path = new List<Walkable>();
    int dist = 0;
    List<Walkable> predecessor = new List<Walkable>();
    Walkable target;

    int Bfs(Walkable start, Walkable target, out List<Walkable> shortestPath) {
        Vector3 currentPos = new Vector3();
        Walkable cube;
        Queue<(Walkable, int)> q = new Queue<(Walkable, int)>();
        
        q.Enqueue((start, dist));
        start.hasVisited = true;
        
        while (q.Count != 0) { // !q.empty() 
            (cube, dist) = q.Dequeue();
            currentPos = cube.transform.position;

            if (currentPos == target.transform.position) {
                shortestPath = predecessor;
                return dist;
            }

            foreach (Walkable adj in cube.adjacentCubes) {
                if (!adj.hasVisited) {
                    q.Enqueue((adj, dist + 1));
                    adj.hasVisited = true; // TODO: need to make false again before using in other process
                    dist += 1;
                    predecessor.Add(adj);
                }
            }
        }

        // path not found
        shortestPath = null;
        return -1;
    }

    List<Walkable> BacktrackPath() {
        while (gameObject.transform != target) {
            // TODO: repeat from end point to start point
        }
        return path;
    }
}