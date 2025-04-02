using UnityEngine;
using System.Collections.Generic;

public class PlayerController : MonoBehaviour {

    List<Walkable> path = new List<Walkable>();
    int dist = 0;
    Dictionary<Walkable, Walkable> predecessor = new Dictionary<Walkable, Walkable>();
    // Transform targetTransform;
    public Walkable targetCube;
    public Vector3 targetWalkpoint;
    private Walkable currentCube;
    public Vector3 currentWalkpoint;

    void Start()
    {
        RayCastDown();
    }

    void Update()
    {
        // TODO: clear
        RayCastDown();

        // TODO: make player as child of cube only when player is not allowed to move (rotating structure)
        if (currentCube != null) {
            transform.parent = currentCube.transform;
        }

        if (Input.GetMouseButtonDown(0)) {
            Ray mouseRay = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit mouseHit;

            if (Physics.Raycast(mouseRay, out mouseHit)) {
                // Walkable exists on the position of mouse
                if (mouseHit.transform.GetComponent<Walkable>() != null) {
                    targetCube = mouseHit.transform.GetComponent<Walkable>();

                    Vector3 targetAxis;

                    targetAxis = mouseHit.normal;
                    targetCube.GetWalkPoint(targetAxis, out targetWalkpoint);
                    // Debug.Log(targetWalkpoint); // confirmed
                    MovePlayer();
                }
            }
        }
    }

    void MovePlayer() {
        transform.position = targetWalkpoint;
    }

    /*
        Set Player's current position by world position
    */
    public void RayCastDown() {
        Ray playerRay = new Ray(transform.GetChild(0).position, -transform.up);
        RaycastHit playerHit;

        if (Physics.Raycast(playerRay, out playerHit)) {
            if (playerHit.transform.GetComponent<Walkable>() != null) {
                currentCube = playerHit.transform.GetComponent<Walkable>();

                Vector3 currentAxis;

                currentAxis = (transform.position - currentCube.transform.position) * 2;
                currentCube.GetWalkPoint(currentAxis, out currentWalkpoint);
                Debug.Log(currentWalkpoint);
                /* 
                NEED REVIEW
                 using local position
                */
            }
        }
    }

    // TODO: make bfs method with Vector3 params since it needs to search walkpoint not cube.
    void Bfs(Vector3 start, Vector3 end)
    {
        Queue<(Vector3, int)> q = new Queue<(Vector3, int)>(); // position, distance

        q.Enqueue((start, 0));
        
        
    }

    // TODO: make backtrace method with Vector3 params since it needs to build path with walkpoints not cubes.
    // return type would be List<Vector3> or List<Vector3, Vector3>
    void BacktracePath() {
        
    }
}