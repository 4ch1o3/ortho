using System;
using System.Linq;
using UnityEngine;

public class CurrentPosManager : MonoBehaviour
{
    Walkable cube;
    Vector3 axis;
    Vector3 point;
    public SurroundDetector detector;
    public PlayerController player;


    public void SelectDetection(Target target)
    {
        if (target != null)
        {
            Vector3 targetAxis = target.axis;
            bool found = false;

            for (int i = 0; i < 6; i++)
            {
                if (detector.detectedCube[i] == null) continue;
                if (detector.detectedCube[i].GetWalkPoint(targetAxis) == Vector3.zero) continue;

                SetCurrent(new Target(detector.detectedCube[i], targetAxis, detector.detectedCube[i].GetWalkPoint(targetAxis)));
                found = true;
                break;
            }
        }
        else if (player.currentCube == null)
        {
            SetCurrent(new Target(detector.detectedCube[3], detector.detectedAxis[3], detector.detectedWalkpoint[3]));
        }
}

    void SetCurrent(Target newCurrent)
    {
        player.currentCube = newCurrent.cube;
        player.currentAxis = newCurrent.axis;
        player.currentPoint = newCurrent.point;
    }
}