using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private static GameManager instance;
    // public List<WalkableModel> edges = new List<WalkableModel>();
    public List<Walkable> cubes = new List<Walkable>();

    public static bool isPlatformRotating = false;
    public static bool isPlayerMoving = false;

    // singleton gamemanager
    void Awake()
    {
        if (instance != null) {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }


    public static int GetAxisIndex(Vector3 axis) {
        axis = SnapAxis(axis);
        if (axis == Vector3.right) { // +X
            return 0;
        }
        else if (axis == -Vector3.right) { // -X
            return 1;
        }
        else if (axis == Vector3.up) { // +Y
            return 2;
        }
        else if (axis == -Vector3.up) { // -Y
            return 3;
        }
        else if (axis == Vector3.forward) { // +Z
            return 4;
        }
        else if (axis == -Vector3.forward) { // -Z
            return 5;
        }
        else {
            return -1; // abnormal
        }
    }
    /*
        Return the closest world axis by inner product
    */
    public static Vector3 SnapAxis(Vector3 rawVec) {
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

        foreach (Vector3 ax in standards) {
            float dot = Vector3.Dot(rawVec.normalized, ax);
            if (dot > maxDot) {
                maxDot = dot;
                bestFit = ax;}
        }
        return bestFit;
    }
}
