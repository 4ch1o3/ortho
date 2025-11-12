 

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

            if (Physics.Raycast(mouseRay, out mouseHit))
            {
                Walkable hitCube = mouseHit.transform.GetComponent<Walkable>();
                // Walkable exists on the position of mouse
                if (hitCube != null)
                {
                    target = SetTarget(hitCube, mouseHit.normal);
                    if (target.cube == null | target.point == null)
                    {
                        Debug.Log($"{target.cube}, {target.axis}, {target.point.worldPosition}");
                    }
                    Debug.Log($"{target.cube}, {target.axis}, {target.point.worldPosition}");
                    if (!currentSetter.SelectCurrent(target, mouseHit.normal))
                    {
                        Debug.Log("[TargetSelector] SelectCurrent Failed.");
                        return;
                    }

                    if (player.currentCube != null && target.cube != null && target.point != null)
                    {
                        bool pathFound = pathfinder.Bfs(player.currentCube, target.cube, player.currentAxis);
                        // // Debug.Log(player.currentAxis);
                        if (pathFound)
                        {
                            mover.AlignToTarget();
                            // mover.FaceToTarget(pathfinder.shortestPath);

                            if (player.currentAxis == target.axis)
                            {
                                
                                player.mover.MovePlayer(pathfinder.shortestPath);

                                // currentSetter.SelectCurrent();
                                mover.target = null;
                                target = null;
                            }
                            else
                            {
                                Debug.Log("axis");
                            }

                        }

                        else
                        {
                            print("failed");
                            pathfinder.Clear();
                            mover.target = null;
                            target = null;
                        }
                    }
                    else
                    {
                        // something is null
                        print($"{player.currentCube}, {target.cube}, {target.point}");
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
                print("ray hit nothing");
            }
        }
        else if (Input.GetMouseButton(0) && player.isMoving)
        {
            Debug.Log($"[TargetSelector] is Moving: {player.isMoving}");
        }
        
    }

    // MAKE TARGET WITH GIVEN HITINFO (WORLD DIR)
    Target SetTarget(Walkable cube, Vector3 dir)
    {
        Vector3 cubeLocalAxis = cube.transform.InverseTransformDirection(dir);
        Target target = new Target(cube, dir, cube.GetPoint(cubeLocalAxis));

        return target;
    }
}