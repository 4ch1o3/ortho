using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private static GameManager instance;
    public List<EdgeStatus> edges = new List<EdgeStatus>();
    public List<Walkable> cubes = new List<Walkable>();

    private List<Walkable> path = new List<Walkable>();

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

    /*
        Return the closest world axis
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
