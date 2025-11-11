using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class Pathfinder : MonoBehaviour
{
    public PlayerController player;
    public List<Walkpoint> shortestPath;

    Dictionary<Walkpoint, Walkpoint> predecessor = new Dictionary<Walkpoint, Walkpoint>();
    int dist = 0;
    List<Walkable> visited = new List<Walkable>();


    // search path with given axis direction
    // dir is world direction
    public bool Bfs(Walkable startCube, Walkable targetCube, Vector3 dir)
    {
        if (startCube == targetCube || dir == Vector3.zero) { Debug.Log($"Start=target or direction {dir}"); return false; };

        if (startCube != player.currentCube)
        {
            print("current Cube not successfully updated. stopping");
            EditorApplication.isPaused = true;
        }

        dist = 0;
        dir = AxisManager.SnapAxis(dir);
        Debug.DrawRay(targetCube.transform.position, dir * 10, Color.green);

        dir = targetCube.transform.InverseTransformDirection(dir);
        Debug.Log($"({targetCube}, {dir})");

        Walkpoint targetPoint = targetCube.GetPoint(dir);
        Walkpoint startPoint = startCube.GetPoint(dir);

        if (targetPoint == null || startPoint == null) 
        {
            return false;
        }

        // position, axis direction, distance
        Queue<(Walkable, Vector3, int)> q = new Queue<(Walkable, Vector3, int)>();

        q.Enqueue((startCube, dir, 0));
        visited.Add(startCube);

        while (q.Count != 0)
        {
            Walkable node;
            (node, dir, dist) = q.Dequeue();
            print($"({node}, {dir}, {dist})");

            Walkpoint point = node.GetPoint(dir); // find walkpoint on the same direction

            // arrive
            if (point == targetPoint)
            {
                // print("arrived");
                Backtrace(targetPoint); // build path from back to front
                return true;
            }

            foreach (Walkable adj in node.adjacentCubes)
            {
                if (adj == null) continue; // search other adjacent node

                Walkpoint adjPoint = adj.GetPoint(dir);

                if (adjPoint != null) // this node HAS point on the required direction
                {
                    if (!visited.Contains(adj))
                    {
                        q.Enqueue((adj, dir, dist + 1));
                        visited.Add(adj);
                        predecessor.TryAdd(adjPoint, point);

                    }
                }
            }
        }
        // didn't find avaliable route
        Debug.Log("[Pathfinder] queue empty");
        Clear();
        return false;
    }

    void Backtrace(Walkpoint targetPoint)
    {
        Walkpoint current = targetPoint;

        while (predecessor.ContainsKey(current))
        {
            shortestPath.Add(current);
            current = predecessor[current];
        }

        shortestPath.Add(current);
        shortestPath.Reverse();

        
    }

    public void Clear()
    {
        shortestPath.Clear();
        dist = 0;
        visited.Clear();
        predecessor.Clear();
    }

    void OnDrawGizmos()
    {
        if (shortestPath.Count > 0)
        {
            foreach (var point in shortestPath)
            {
                Gizmos.DrawSphere(point.worldPosition, 0.2f);
            }

        }
    }
}