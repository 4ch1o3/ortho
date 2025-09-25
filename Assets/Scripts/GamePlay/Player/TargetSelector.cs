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
        if (GameManager.instance.isPlatformRotating || GameManager.instance.isPlayerMoving) return;

        if (player == null) return;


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


            // TODO: add indicator on mouse hit

            if (Physics.Raycast(mouseRay, out mouseHit))
            {

                Walkable hitCube = mouseHit.transform.GetComponent<Walkable>();
                // Walkable exists on the position of mouse
                if (hitCube != null)
                {
                    // DONT MAKE TARGET WHEN NORMAL IS NOT IN PLAYER'S DETECTED AXIS

                    // MAKE TARGET
                    target = SetTarget(hitCube, mouseHit.normal);
                    currentSetter.SelectCurrent(target);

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
                                // mover.AlignToTarget();
                                StartCoroutine(mover.MovePlayer(pathfinder.shortestPath));

                                currentSetter.SelectCurrent(null);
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
                            // print("failed");
                            pathfinder.Clear();
                            mover.target = null;
                            target = null;
                        }
                    }
                    else
                    {
                        print($"{player.currentCube}, {target.cube}, {target.point}");
                    }

                }
                else
                {
                    print(mouseHit.transform.GetComponent<MeshCollider>().name);
                }
            }
            else
            {
                print("ray hit nothing");
            }
        }
    }

    // MAKE TARGET WITH GIVEN HITINFO (WORLD DIR)
    Target SetTarget(Walkable cube, Vector3 dir)
    {
        Vector3 cubeLocalAxis = cube.transform.InverseTransformDirection(dir);
        Target target = new Target(cube, dir, cube.GetPoint(cubeLocalAxis));

        // print($"dir: {dir}");
        // print($"did set target: {target.point.worldPosition}");
        return target;
    }
}