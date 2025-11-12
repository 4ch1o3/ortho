using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;

using UnityEditor;
using UnityEngine;
using UnityEngine.Scripting.APIUpdating;
using UnityEngine.SocialPlatforms;

public class PlayerMover : MonoBehaviour {

    public float moveSpeed = 5f;
    public PlayerController player;
    Pathfinder pathfinder;
    CurrentSetter currentSetter;
    Detector detector;
    public Target target;
    public Coroutine moveCoroutine;

    void Start()
    {
        pathfinder = player.GetComponent<Pathfinder>();
        currentSetter = player.GetComponent<CurrentSetter>();
        detector = player.GetComponent<Detector>();

    }

    public void AlignToTarget()
    {
        target = player.GetComponent<TargetSelector>().target;


        if (target == null) return;

        Vector3 currentUp = player.transform.up;
        // World space axis
        Vector3 targetUp = target.axis;

        // on the same normal
        if (Vector3.Dot(currentUp, targetUp) > 0.99f)
        {
            return;
        }

        Vector3 currentForward = player.transform.forward;
        Vector3 newForward = Vector3.ProjectOnPlane(currentForward, targetUp);

        if (newForward.sqrMagnitude < 0.01f)
        {
            Vector3 currentRight = player.transform.right;
            newForward = Vector3.ProjectOnPlane(currentRight, targetUp);
        }

        Quaternion targetRotation = Quaternion.LookRotation(newForward, targetUp);

        player.transform.rotation = targetRotation;
        // Debug.Log("AlignPlayer:" + player.transform.rotation);
    }

    public void AlignToTarget(Vector3 up)
    {
        Vector3 currentUp = player.transform.up;

        // on the same normal
        if (Vector3.Dot(currentUp, up) > 0.99f) {
            return;
        }

        Vector3 currentForward = player.transform.forward;
        Vector3 newForward = Vector3.ProjectOnPlane(currentForward, up);

        if (newForward.sqrMagnitude < 0.01f)
        {
            Vector3 currentRight = player.transform.right;
            newForward = Vector3.ProjectOnPlane(currentRight, up);
        }

        Quaternion targetRotation = Quaternion.LookRotation(newForward, up);

        player.transform.rotation = targetRotation;
        Debug.Log("[AlignPlayer] to " + player.transform.rotation);
    }

    public void MovePlayer(List<Walkpoint> shortestPath)
    {
        if (moveCoroutine != null)
        {
            StopCoroutine(moveCoroutine);
        }

        moveCoroutine = StartCoroutine(MovePlayerCoroutine(shortestPath));
    }

    IEnumerator MovePlayerCoroutine(List<Walkpoint> shortestPath)
    {
        player.isMoving = true;
        player.animator.SetBool("isWalking", true);
        player.PlayWalkingSound();

        for (int i = 1; i < shortestPath.Count; i++)
        {
            float segmentDist = Vector3.Distance(shortestPath[i - 1].worldPosition, shortestPath[i].worldPosition);
            bool isIllusionDist = segmentDist > 1.1f;

            while (Vector3.Distance(transform.position, shortestPath[i].worldPosition) > 0.01f)
            {
                Vector3 nextPointPos = shortestPath[i].worldPosition;

                /** Rotation to next node */
                if (!isIllusionDist)
                {
                    Vector3 direction = nextPointPos - transform.position;

                    if (direction.sqrMagnitude > 0.01f)
                    {
                        Vector3 newForward = AxisManager.SnapAxis(direction);
                        transform.rotation = Quaternion.LookRotation(newForward, transform.up);
                    }
                }
                
                transform.position = Vector3.MoveTowards(transform.position, nextPointPos, Time.deltaTime * moveSpeed * segmentDist);

                player.currentCube = shortestPath[i].parent;
                player.currentPoint = shortestPath[i];

                yield return null;
            }
        }

        player.isMoving = false;
        player.animator.SetBool("isWalking", false);
        player.StopWalkingSound();
        pathfinder.Clear();

        detector.Detect();
        currentSetter.SelectCurrent();

        yield return new WaitForEndOfFrame();
    }

    public bool ForceQuitMoving()
    {
        Debug.Log("[Jump] coroutine called");
        if (moveCoroutine != null)
        {
            Debug.Log("[PlayerMover] previous coroutine is not finished. force quitting.");
            
            StopCoroutine(moveCoroutine);
            player.StopWalkingSound();
            moveCoroutine = null;
            pathfinder.Clear();
            return true;
        }

        return false;
    }

    public IEnumerator JumpToNextPlatform()
    {
        if (!PlatformController.instance.isPastPlatformAlive())
        {
            Debug.LogWarning("[JumpNext] past platform invalid");
        }

        (Walkable cube, Vector3 localDirection) = PlatformController.instance.GetStartingPoint();

        Walkable nextCube = PlatformController.instance.currentPlatform.cubes.FirstOrDefault(c => c.name == cube.name);
        Vector3 nextAxis = localDirection;
        Walkpoint nextPoint = nextCube.GetPoint(nextAxis);

        // Debug.Log($"{ PlatformController.instance.isPastPlatformAlive() }");

        player.EmitTpParticle();


        Debug.Log("[Jump] player leaving...");
        
        Debug.Log($"[Jump] next | cube: {nextCube.name}, axis: {nextAxis}, point: {nextPoint.worldPosition}");
        Debug.Log("[Jump] yield return finished");

        player.animator.SetBool("isLeaving", true);
        player.animator.SetBool("isWalking", false);
        yield return new WaitForSeconds(0.25f);

        player.currentCube = nextCube;
        player.currentAxis = nextAxis;

        AlignToTarget(player.currentCube.transform.TransformDirection(player.currentAxis));
        
        player.currentPoint = nextPoint;
        player.transform.position = player.currentPoint.worldPosition;
        
        player.animator.SetBool("isLeaving", false);
        player.animator.SetBool("isArriving", true);
        yield return new WaitForSeconds(0.75f);
        player.animator.SetBool("isArriving", false);


        player.currentSetter.SelectCurrent();

        // at last, disable past platform
        PlatformController.instance.DropPastPlatform();
        player.isMoving = false;

        yield return null;
    }
}