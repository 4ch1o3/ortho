using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public class Platform : MonoBehaviour
{
    public bool isActive = false;
    public bool isFixed = false;
    public bool canRotateY = true;
    public bool canRotateZ = true;
    
    public List<GameObject> illusionPlane = new List<GameObject>();
    public int id;

    public List<Walkable> cubes = new List<Walkable>();
    public Bounds bounds;

    void Awake()
    {
        cubes.Clear();
        GetWalkableList();
        // CalculateBounds();
    }

    void GetWalkableList()
    {
        int childCount = gameObject.transform.childCount;

        for (int i = 0; i < childCount; i++)
        {
            if (transform.GetChild(i).GetComponent<Walkable>() != null)
            {
                cubes.Add(transform.GetChild(i).GetComponent<Walkable>());
            }
            else if (transform.GetChild(i).CompareTag("Illusion"))
            {
                illusionPlane.Add(transform.GetChild(i).gameObject);
            }
        }

    }

    
    // Bounds CalculateBounds()
    // {
    //     bounds = new Bounds(this.transform.position, Vector3.one);
    //     Collider[] colliders = GetComponentsInChildren<Collider>();
    //     foreach (Collider c in colliders) {
    //         bounds.Encapsulate(c.bounds);
    //     }
    //     return bounds;
    // }

    void OnDrawGizmos()
    {
        if (isFixed) return;
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position, new Vector3(9f, 9f, 9f));
    }

    
}
