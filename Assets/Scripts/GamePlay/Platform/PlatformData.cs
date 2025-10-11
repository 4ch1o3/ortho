using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class WalkableConnection
{
    [SerializeField]
    public Walkable fromCube;
    public Walkable toCube;
    public int axis;
}

[Serializable]
public class IllusionState
{
    public List<Quaternion> illusionAngles;
    public List<WalkableConnection> walkableConnections;
    // In case of setting some of the planes active
    public List<GameObject> illusionPlaneSet;
    public bool isPlayerOnTop;
}

[CreateAssetMenu(fileName = "PlatformData", menuName = "Scriptable Objects/PlatformData")]
public class PlatformData : ScriptableObject
{
    public int platformId;
    public int platformType;
    public List<IllusionState> illusionStates;
    public bool canRotateY;
    public bool canRotateZ;
    public Walkable startCube;
    public Vector3 startLocalAxis;
}
