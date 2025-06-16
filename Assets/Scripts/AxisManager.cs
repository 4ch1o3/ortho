using System;
using Unity.VisualScripting;
using UnityEngine;

class Axis
{
    public static Vector3 posX = Vector3.right;
    public static Vector3 negX = -Vector3.right;
    public static Vector3 posY = Vector3.up;
    public static Vector3 negY = -Vector3.up;
    public static Vector3 posZ = Vector3.forward;
    public static Vector3 negZ = -Vector3.forward;
    
}
public class AxisManager : MonoBehaviour {
    public static int GetAxisIndex(Vector3 axis) {
        axis = SnapAxis(axis);
        if (axis == Axis.posX) { // +X
            return 0;
        }
        else if (axis == Axis.negX) { // -X
            return 1;
        }
        else if (axis == Axis.posY) { // +Y
            return 2;
        }
        else if (axis == Axis.negY) { // -Y
            return 3;
        }
        else if (axis == Axis.posZ) { // +Z
            return 4;
        }
        else if (axis == Axis.negZ) { // -Z
            return 5;
        }
        else {
            return -1; // abnormal
        }
    }

    public static Vector3 GetAxisByIndex(int idx)
    {
        switch (idx)
        {
            case 0:
                return Axis.posX;
            case 1:
                return Axis.negX;
            case 2:
                return Axis.posY;
            case 3:
                return Axis.negY;
            case 4:
                return Axis.posZ;
            case 5:
                return Axis.negZ;
            default:
                throw new IndexOutOfRangeException(); // zero vector
        }

    }
    /*
        Return the closest world axis by inner product
    */
    public static Vector3 SnapAxis(Vector3 rawVec)
    {
        Vector3[] standards = new Vector3[]
        {
            Vector3.right,
            Vector3.left,
            Vector3.up,
            Vector3.down,
            Vector3.forward,
            Vector3.back,
        };

        Vector3 bestFit = standards[0]; // initialize
        float maxDot = -1f;

        foreach (Vector3 ax in standards)
        {
            float dot = Vector3.Dot(rawVec.normalized, ax);
            if (dot > maxDot)
            {
                maxDot = dot;
                bestFit = ax;
            }
        }
        return bestFit;
    }
}