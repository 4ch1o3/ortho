using System.Collections;
using System.Collections.Generic;

using DG.Tweening;

using UnityEditor;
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
            Vector3 currentRight = player.transform.right;
            newForward = Vector3.ProjectOnPlane(currentRight, targetUp);
            // newForward = currentUp;
        }

        Quaternion targetRotation = Quaternion.LookRotation(newForward, targetUp);

        EditorApplication.isPaused = true;
        player.transform.rotation = targetRotation;
        Debug.Log("AlignPlayer:" + player.transform.rotation);
    }


    public IEnumerator MovePlayer(List<Walkpoint> shortestPath)
    {
        // EditorApplication.isPaused = true;
        player.isMoving = true;
        GameManager.instance.isPlayerMoving = true;
        player.animator.SetBool("isWalking", true);


        for (int i = 1; i < shortestPath.Count; i++)
        {
            Vector3 nextPointPos = shortestPath[i].worldPosition;

            // ERROR WHEN MOVING PERPENDICULAR FACES
            /** Rotation to next node */
            Vector3 newForward = AxisManager.SnapAxis(nextPointPos - transform.position);
            Debug.Log($"{newForward}");


            Debug.Log("MovePlayer:" + player.transform.rotation);
            transform.rotation = Quaternion.LookRotation(newForward, transform.up);
            /***/

            while (Vector3.Distance(transform.position, nextPointPos) > 0.01f)
            {
                // Debug.Log($"upwards: {transform.up}, forward: {transform.forward}\nnextPointPos(world): {nextPointPos}, current: {transform.position}");
                transform.position = Vector3.MoveTowards(transform.position, nextPointPos, Time.deltaTime * moveSpeed * 10);

                player.currentPoint = shortestPath[i];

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