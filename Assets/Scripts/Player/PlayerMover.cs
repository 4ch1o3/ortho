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

    public void FaceToTarget()
    {
        target = player.GetComponent<TargetSelector>().target;
        if (target == null) return;

        Vector3 currentUp = player.transform.up;
        Vector3 targetUp = target.axis;

        if (Vector3.Dot(currentUp, targetUp) > 0.99f) return;

        Vector3 currentForward = player.transform.forward;
        Vector3 newForward = Vector3.ProjectOnPlane(currentForward, targetUp);

        if (newForward.sqrMagnitude < 0.01f)
        {
            Vector3 currentRight = player.transform.right;
            newForward = Vector3.ProjectOnPlane(currentRight, targetUp);
        }

        Quaternion targetRotation = Quaternion.LookRotation(newForward, targetUp);

        player.transform.rotation = targetRotation;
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
        PlatformController.instance.DisablePastPlatform();
        
        yield return new WaitForEndOfFrame(); 
    }
}