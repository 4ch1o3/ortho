using System.Collections;
using System.Collections.Generic;
using UnityEngine;
    
    public class PlayerMover : MonoBehaviour {

    public float moveSpeed = 2f;
    public PlayerController player;
    Pathfinder pathfinder;
    CurrentPosManager currentSetter;
    public Target target;

    void Start()
    {
        target = player.GetComponent<TargetSelector>().target;
        pathfinder = player.GetComponent<Pathfinder>();
        currentSetter = player.GetComponent<CurrentPosManager>();
    }
    public void FaceToTarget()
{
        print("called, rotation");
        Vector3 prev = PlayerController.instance.currentAxis;
        Vector3 targetDir = target.axis;

        var rotMatrix = Quaternion.FromToRotation(prev, targetDir);
        player.transform.rotation = rotMatrix;

    }

    public IEnumerator MovePlayer(Vector3 currentPoint, List<Vector3> shortestPath)
    {
        FaceToTarget();
        player.isMoving = true;
        foreach (Vector3 point in shortestPath)
        {
            while (Vector3.Distance(transform.position, point) > 0.01f)
            {
                transform.position = Vector3.MoveTowards(transform.position, point, Time.deltaTime * moveSpeed * 10);
                player.currentPoint = point;

                yield return null;
            }
        }
        player.isMoving = false;
        pathfinder.Clear();
        yield return new WaitForEndOfFrame(); 
        currentSetter.SelectDetection(null);
    }
}