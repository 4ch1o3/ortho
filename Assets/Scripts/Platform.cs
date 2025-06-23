using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public class Platform : MonoBehaviour
{
    public bool isActive = false;
    public bool isFixed = false;
    public int id;

    public List<Walkable> cubes = new List<Walkable>();

    void Awake()
    {
        GetWalkableList();
    }

    void GetWalkableList()
    {
        GameObject currentPlatform = gameObject;

        Walkable[] children = currentPlatform.GetComponentsInChildren<Walkable>();
        int childCount = gameObject.transform.childCount;
        for (int i = 0; i < childCount; i++)
        {
            cubes.Add(transform.GetChild(i).GetComponent<Walkable>());
        }
    }

}
