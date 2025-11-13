 
using System;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

public class CurrentSetter : MonoBehaviour
{
    public Detector detector;
    public PlayerController player;
    public PlayerMover mover;
    Pathfinder pathfinder;

    void Start()
    {
        pathfinder = player.GetComponent<Pathfinder>();
    }

    public bool SelectCurrent()
    {
        detector.Detect();

        Walkable bestCube = null;
        Vector3 bestPoint = Vector3.zero;
        Vector3 bestAxis = Vector3.zero;
        float bestScore = -1f;
        for (int i = 0; i < 6; i++)
        {
            if (detector.detectedCube[i] != null)
            {
                float alignmentScore = Vector3.Dot(transform.up, detector.detectedAxis[i]);

                if (alignmentScore > bestScore)
                {
                    bestScore = alignmentScore;
                    bestCube = detector.detectedCube[i];
                    bestAxis = detector.detectedAxis[i];

                    break;
                }
            }
        }

        if (bestCube != null)
        {
            player.currentCube = bestCube;
            player.currentAxis = bestAxis;
            Vector3 localAxis = transform.InverseTransformDirection(bestAxis);

            if (Vector3.Dot(player.currentAxis, player.transform.up) > 0.99f)
            {
                player.currentPoint = player.currentCube.GetPoint(localAxis);
                Debug.Log($"[CurrentSetter] New current selected: {bestCube.name}, {bestAxis}, {localAxis}");

                player.transform.parent = player.currentCube.transform;
                return true;
            }
            else
            {
                Debug.Log($"let's stop here");
                #if UNITY_EDITOR
                EditorApplication.isPaused = true;
                #endif
                return false;
            }
        }
        else
        {
            if (player.currentPoint != null)
            {
                try
                {
                    player.transform.position = player.currentPoint.worldPosition;
                    return true;
                }
                catch (NullReferenceException e)
                {
                    Debug.LogWarning($"{e}: [CurrentSetter] Failed to find any walkable ground.");
                    return false;
                }
            }
            Debug.Log("[SelectCurrent] currentPoint is null");
            return false;

        }
    }

    // targetAxis is world direction
    public bool SelectCurrent(Target target, Vector3 targetAxis)
    {
        detector.Detect();

        Vector3 cubeLocalTargetAxis;

        // Case: no target
        if (target == null || player.currentCube == null)
        {
            Debug.Log($"[SelectCurrent] target: {target}, currentCube: {player.currentCube}");
            return SelectCurrent();
        }

        cubeLocalTargetAxis = target.cube.transform.InverseTransformDirection(targetAxis);

        // Case: no point exists on the direction
        if (target.cube.GetPoint(cubeLocalTargetAxis) == null)
        {
            Debug.Log($"[SelectCurrent] there is no point on {target.cube}, {cubeLocalTargetAxis}");
            return false;
        }

        // VALID target cube, axis, and currentCube
        // search if targetaxis is included in detection
        int targetAxisIndex = -1;
        for (int i = 0; i < 6; i++)
        {
            // Debug.Log($"[SelectCurrent] ith detection: {detector.detectedAxis[i]}, target: {targetAxis}");
            if (detector.detectedAxis[i] == targetAxis)
            {
                targetAxisIndex = i;
                break;
            }
        }

        if (targetAxisIndex != -1)
        {
            Debug.Log($"[CurrentSetter] successfully found targetaxisindex: {targetAxisIndex}");
            player.currentCube = detector.detectedCube[targetAxisIndex];
            player.currentAxis = detector.detectedAxis[targetAxisIndex];

            cubeLocalTargetAxis = player.currentCube.transform.InverseTransformDirection(targetAxis);
            
            player.currentPoint = player.currentCube.GetPoint(cubeLocalTargetAxis);

            player.transform.position = player.currentPoint.worldPosition;

            return true;
        }

        Debug.Log("[SelectCurrent] targetAxisIndex is not changed from -1");
        return false;
    }
}