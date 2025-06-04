using System;
using UnityEngine;
using UnityEngine.Animations;

[Serializable]
public class Target
{
    public Walkable cube;
    public Vector3 axis;
    public Vector3 point;

    public Target(Walkable cube, Vector3 axis, Vector3 point)
    {
        this.cube = cube;
        this.axis = axis;
        this.point = point;
    }
}

public class TargetSelector : MonoBehaviour
{
    public Target target;
    public PlayerController player;
    Pathfinder pathfinder;
    PlayerMover mover;
    CurrentPosManager currentSetter;


    void Awake()
    {
        // if (target != null)
        // {
        //     target = null;
        // }

        pathfinder = player.GetComponent<Pathfinder>();
        mover = player.GetComponent<PlayerMover>();
        currentSetter = player.GetComponent<CurrentPosManager>();
    }

    void Update()
    {
        if (GameManager.isPlatformRotating || GameManager.isPlayerMoving) return;

        if (player == null) return;


        if (player.currentCube != null)
        {
            transform.parent = player.currentCube.transform;
        }
        else
        {
            
            player.detector.Detect();
            if (player.currentCube != null)
            {
                transform.parent = player.currentCube.transform;
            }
            
        }

        if (Input.GetMouseButtonDown(0) && !player.isMoving)
        {
            Ray mouseRay = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit mouseHit;
            Debug.DrawRay(mouseRay.origin, mouseRay.direction * 10f, Color.red, 1f);
            if (Physics.Raycast(mouseRay, out mouseHit))
            {
                // Walkable exists on the position of mouse
                if (mouseHit.transform.GetComponent<Walkable>() != null)
                {
                    Debug.Log($"{mouseHit.transform.GetComponent<Walkable>()}");
                    SetTarget(mouseHit.transform.GetComponent<Walkable>(), AxisManager.SnapAxis(mouseHit.normal));

                    if (player.currentCube != null && target.cube != null && target.axis != Vector3.zero)
                    {
                        bool pathFound = pathfinder.Bfs(player.currentCube, target.cube, player.currentAxis);
                        if (pathFound)
                        {
                            // AlignPlayer(targetAxis);
                            StartCoroutine(mover.MovePlayer(player.GetCurrentWalkpoint(), pathfinder.shortestPath));
                        }
                        else
                        {
                            print("failed");
                            pathfinder.Clear();
                        }
                    }
                    else
                    {
                        print($"{player.currentCube}");
                    }

                }
                Debug.Log($"hit: {mouseHit.transform.name}");
            }
        }
    }

    Target SetTarget(Walkable cube, Vector3 dir)
    {
        Debug.Log($"{cube}, {dir}");
        target = new Target(cube, dir, cube.GetWalkPoint(dir)); 
        currentSetter.SelectDetection(target);

        // Debug.Log($"{target.cube}, {target.axis}, {target.point}");
        return target;
    }
}