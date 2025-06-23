using System;
using UnityEditor;
using UnityEngine;

public class CurrentSetter : MonoBehaviour
{
    public Detector detector;
    public PlayerController player;
    public PlayerMover mover;

    void Update()
    {
        // TODO (CONNECTED TO BELOW)
        // IF PLAYER CURRENT AXIS DOESN'T MATCH WORLD -SPACE AXIS, UPDATE AXIS
        // IF SAME RETURN
    }

    public void SelectCurrent(Target target)
    {
        // DEFAULT CASE
        if (target == null)
        {
            print("null target, current updating start");
            player.currentCube = detector.detectedCube[3];

            print($"detected down: {detector.detectedAxis[3]}");
            player.currentAxis = detector.detectedAxis[3];

            // TODO: ALIGN AXIS WHEN ROTATED
            Vector3 cubeLocalAxis = player.currentCube.transform.InverseTransformDirection(player.currentAxis);
            // player.currentAxis = cubeLocalAxis;

            player.currentPoint = player.currentCube.GetPoint(cubeLocalAxis);

            // if (player.currentCube.transform.TransformDirection(player.currentPoint.localPosition) != player.currentAxis)
            // {
            print($"real player direction: {player.currentCube.transform.TransformDirection(player.currentPoint.localPosition)}, but set as: {player.currentAxis}");
            // player.currentAxis = 
            // }
        }

        else
        {
            // GET AXIS(LOCAL POINT) OF TARGET
            // FIND IF A DETECTION ALIGNS WITH THE TARGET
            // IF TRUE SET INDEX 
            for (int i = 0; i < 6; i++)
            {
                Vector3 axis = detector.detectedAxis[i];
                if (axis == target.axis && player.currentCube != target.cube)
                {
                    player.currentCube = detector.detectedCube[i];

                    // ROTATE FIRST AND UPDATE CURRENT AXIS
                    mover.FaceToTarget();

                    // WORLD
                    player.currentAxis = detector.detectedAxis[i];

                    Vector3 localAxis = transform.InverseTransformDirection(player.currentAxis);
                    // GET POINT IN WALKABLE-LOCAL SPACE
                    player.currentPoint = player.currentCube.GetPoint(localAxis);

                    if (player.currentPoint != null)
                    {
                        // MOVE TO NEW CURRENT POSITION
                        player.transform.position = player.currentPoint.worldPosition;
                    }


                }
            }
        }
    }
}