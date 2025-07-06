using System.Collections;
using System.Collections.Generic;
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

        Vector3 prev = PlayerController.instance.currentAxis; // local
        Vector3 targetDir = target.axis; // local
        Debug.Log($"prev: {prev}, target: {targetDir}");

        if (Vector3.Dot(prev, targetDir) == 1) return;

        print("rotation");
        var rotMatrix = Quaternion.FromToRotation(prev, targetDir);
        player.transform.rotation = rotMatrix;

    }

    public IEnumerator MovePlayer(List<Walkpoint> shortestPath)
    {
        player.isMoving = true;
        GameManager.instance.isPlayerMoving = true;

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
        pathfinder.Clear();

        // UPDATE DETECTION BEFORE RETURN
        detector.Detect();
        currentSetter.SelectCurrent(null);
        yield return new WaitForEndOfFrame(); 
    }
}