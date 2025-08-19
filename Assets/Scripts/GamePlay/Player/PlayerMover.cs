using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;
    
    public class PlayerMover : MonoBehaviour {

    public float moveSpeed = 2f;
    public PlayerController player;
    Pathfinder pathfinder;
    CurrentSetter currentSetter;
    Detector detector;
    public Target target;
    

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
        Vector3 targetUp = target.axis;

        // on the same normal
        if (Vector3.Dot(currentUp, targetUp) > 0.99f) {
            // face to target
            // World
            // Debug.Log("currentUp" + currentUp);
            return;
        }

        Vector3 currentForward = player.transform.forward;
        // Debug.Log("currentForward" + currentForward);
        Vector3 newForward = Vector3.ProjectOnPlane(currentForward, targetUp);
        // Debug.Log("new Forward" + newForward);

        if (newForward.sqrMagnitude < 0.01f)
        {
            // Vector3 currentRight = player.transform.right;
            // newForward = Vector3.ProjectOnPlane(currentRight, targetUp);
            newForward = currentUp;
        }

        Quaternion targetRotation = Quaternion.LookRotation(newForward, targetUp);

        player.transform.rotation = targetRotation;
    }

    public void FaceToTarget(List<Walkpoint> shortestPath)
    {
        // shortestPath[0] == currentPosition
        // Debug.Log($"first elem in shortestPath: {shortestPath[1].worldPosition}, current: {transform.position}");
        Vector3 nextPoint = shortestPath[1].worldPosition;
        Vector3 currentPoint = transform.position;

        // new forward
        Vector3 diff = new Vector3(nextPoint.x - currentPoint.x, nextPoint.y - currentPoint.y, nextPoint.z - currentPoint.z);

        Quaternion yawRotation = Quaternion.LookRotation(diff);
        player.transform.rotation = yawRotation;
    }

    public IEnumerator MovePlayer(List<Walkpoint> shortestPath)
    {
        player.isMoving = true;
        GameManager.instance.isPlayerMoving = true;
        player.animator.SetBool("isWalking", true);

        foreach (Walkpoint point in shortestPath)
        {
            while (Vector3.Distance(transform.position, point.worldPosition) > 0.01f)
            {
                transform.position = Vector3.MoveTowards(transform.position, point.worldPosition, Time.deltaTime * moveSpeed * 10);

                player.currentPoint = point;

                yield return null;
            }
        }
        player.isMoving = false;
        GameManager.instance.isPlayerMoving = false;
        player.animator.SetBool("isWalking", false);
        pathfinder.Clear();

        // UPDATE DETECTION BEFORE RETURN
        detector.Detect();
        currentSetter.SelectCurrent(null);

        yield return new WaitForEndOfFrame();
        PlatformController.instance.DisablePastPlatform();
    }
}