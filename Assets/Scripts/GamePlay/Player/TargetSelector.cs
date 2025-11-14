 

using System;
using UnityEditor;
using UnityEngine;


[Serializable]
public class Target
{
    public Walkable cube;

    public Vector3 axis; // local pos
    public Walkpoint point;

    public Target(Walkable cube, Vector3 localPos, Walkpoint worldPos)
    {
        this.cube = cube;
        this.axis = localPos; // SAME MEANING WITH AXIS IN LOCAL SPACE
        this.point = worldPos;
    }
}

public class TargetSelector : MonoBehaviour
{
    public Target target;
    public PlayerController player;
    Pathfinder pathfinder;
    PlayerMover mover;
    CurrentSetter currentSetter;


    void Awake()
    {
        pathfinder = player.GetComponent<Pathfinder>();
        mover = player.GetComponent<PlayerMover>();
        currentSetter = player.GetComponent<CurrentSetter>();
    }

    void Update()
    {
        if (GameManager.instance.isPlatformRotating || player.isMoving)
        {
            // Debug.Log($"platform is rotating or player is moving: {GameManager.instance.isPlatformRotating}, {player.isMoving}");
            return;
        }

        if (player == null)
        {
            Debug.Log("null player");
            return;
        }

        if (player.currentCube != null)
        {
            transform.parent = player.currentCube.transform;
        }
        // currentCube null
        else
        {

        }

        if (Input.GetMouseButtonDown(0) && !player.isMoving)
        {
            Ray mouseRay = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit mouseHit;
            Debug.Log("click catch");

            // mouse ray hits
            if (Physics.Raycast(mouseRay, out mouseHit))
            {
                Walkable hitCube = mouseHit.transform.GetComponent<Walkable>();
                // Walkable exists on the position of mouse
                if (hitCube != null)
                {
                    target = SetTarget(hitCube, mouseHit.normal);
                    if (target.cube == null || target.point == null) return;
                    if (!currentSetter.SelectCurrent(target, mouseHit.normal)) return;
                    Debug.Log($"{target.cube}, {target.axis}, {target.point}");

                    // target cube and points are not null at this point, and also current properties are set properly.
                    // GUARD
                    if (player.currentCube != null && target.cube != null && target.point != null)
                    {
                        bool pathFound = pathfinder.Bfs(player.currentCube, target.cube, player.currentAxis);
                        if (pathFound)
                        {
                            mover.AlignToTarget();
                            // mover.FaceToTarget(pathfinder.shortestPath);

                            if (player.currentAxis == target.axis)
                            {
                                player.mover.MovePlayer(pathfinder.shortestPath);
                                // clear
                                mover.target = null;
                                target = null;
                            }
                            else
                            {
                                // target axis and player's axis aren't aligned
                            }
                        }

                        // path not found
                        else
                        {
                            // clear
                            pathfinder.Clear();
                            mover.target = null;
                            target = null;
                        }
                    }
                }
                else
                {
                    // DEBUG: clicked other collider
                    // DEBUG: cannot print when player is clicked
                    // print(mouseHit.transform.GetComponent<MeshCollider>().name);
                }
            }
            else
            {
                // DEBUG: clicked but no collider detected
                // print("ray hit nothing");
            }
        }
        else if (Input.GetMouseButton(0) && player.isMoving)
        {
            // Debug.Log($"[TargetSelector] is Moving: {player.isMoving}");
        }
    }

    /// <summary>
    /// Make target with clicked cube, *world* direction axis. Target point is set here 
    ///
    /// </summary>
    /// <param name="cube"></param>
    /// <param name="dir"></param>
    /// <returns></returns>
    Target SetTarget(Walkable cube, Vector3 dir)
    {
        Vector3 cubeLocalAxis = cube.transform.InverseTransformDirection(dir);
        // target point can be null
        Target target = new Target(cube, dir, cube.GetPoint(cubeLocalAxis));

        return target;
    }
}