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
            currentSetter.SelectCurrent(null);    
        }

        if (Input.GetMouseButtonDown(0) && !player.isMoving)
        {
            Ray mouseRay = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit mouseHit;
            Debug.DrawRay(mouseRay.origin, mouseRay.direction * 10f, Color.red, 1f);
            if (Physics.Raycast(mouseRay, out mouseHit))
            {
                Walkable hitCube = mouseHit.transform.GetComponent<Walkable>();
                // Walkable exists on the position of mouse
                if (hitCube != null)
                {
                    Debug.Log($"set target dir: {mouseHit.normal}");

                    // MAKE TARGET
                    target = SetTarget(hitCube, mouseHit.normal);
                    print($"target: {target.cube}, target point: {target.point.localPosition}");
                    currentSetter.SelectCurrent(target);

                    if (player.currentCube != null && target.cube != null && target.point != null)
                    {
                        bool pathFound = pathfinder.Bfs(player.currentCube, target.cube, player.currentAxis);
                        if (pathFound)
                        {
                            mover.FaceToTarget();

                            if (player.currentAxis == target.axis)
                            {
                                print($"player current axis: {player.currentAxis}, target: {target.axis}");
                                StartCoroutine(mover.MovePlayer(pathfinder.shortestPath));

                                currentSetter.SelectCurrent(null);
                                mover.target = null;
                                target = null;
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
                        print($"{player.currentCube}, {player.currentAxis}, {player.currentPoint.localPosition}");
                    }

                }
                // Debug.Log($"hit: {mouseHit.transform.name}");
            }
        }
    }

    // MAKE TARGET WITH GIVEN HITINFO (WORLD DIR)
    Target SetTarget(Walkable cube, Vector3 dir)
    {
        Vector3 cubeLocalAxis = cube.transform.InverseTransformDirection(dir);
        Target target = new Target(cube, dir, cube.GetPoint(cubeLocalAxis));

        print($"dir: {dir}");
        print($"did set target: {target.point.worldPosition}");
        return target;
    }
}