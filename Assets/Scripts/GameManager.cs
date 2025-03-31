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

    void Start()
    {
        BuildConnection();
    }

    void BuildConnection() {

    }

}
