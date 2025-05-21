using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using TMPro;

public class PlayerController : MonoBehaviour
{

    public List<Vector3> shortestPath = new List<Vector3>();
    public int dist = 0;

    public List<Walkable> visited = new List<Walkable>();

    // point, predecessor of the point
    Dictionary<Vector3, Vector3> predecessor = new Dictionary<Vector3, Vector3>();
    // Transform targetTransform;
    public static Walkable targetCube;
    Vector3 targetWalkpoint;
    public static Walkable currentCube;
    public Vector3 currentAxis;

    Vector3 prevAxis;

    [SerializeField]
    public static Vector3 currentWalkpoint;
    // List<Vector3> axes = new List<Vector3>();

    public Walkable[] detectedCube = new Walkable[6]; // default ??
    public Vector3[] detectedAxis = new Vector3[6];
    Vector3[] detectedWalkpoint = new Vector3[6];
    Walkable prevCube;
    Vector3 prevPlayerDirection;
    Vector3 targetAxis;
    public float moveSpeed = 2f;
    public bool isMoving = false;

    public Vector3[] axes;

    public TMP_Text text;

    public void SetAxes()
    {
        axes = new Vector3[] {
            transform.right, -transform.right,
            transform.up, -transform.up,
            transform.forward, -transform.forward
        };
    }

    void Awake()
    {
        text = GameObject.Find("AngleUI").GetComponent<TMP_Text>();
        SetAxes(); // set player local axis system
        Vector3 initialPosition = transform.position;
        Clear();

        transform.position = initialPosition; // init
        InitCurrent();
        // Detect();
    }


    // call only once at the last moment of Awake
    void InitCurrent()
    {
        Detect(); // initial detection
        // Debug.Log($"{gameObject}:\ndetectedCube: [{detectedCube[0]},{detectedCube[1]},{detectedCube[2]},{detectedCube[3]},{detectedCube[4]},{detectedCube[5]}\ndetectedAxis: [{detectedAxis[0]}, {detectedAxis[1]}, {detectedAxis[2]}, {detectedAxis[3]}, {detectedAxis[4]}, {detectedAxis[5]}]\ndetectedPoints: [{detectedWalkpoint[0]}, {detectedWalkpoint[1]}, {detectedWalkpoint[2]}, {detectedWalkpoint[3]}, {detectedWalkpoint[4]}, {detectedWalkpoint[5]}, ]");
        SetCurrent(Vector3.zero); // init with default
    }

    void Update()
    {
        if (GameManager.isPlatformRotating || GameManager.isPlayerMoving) return;

        Detect();
        SetCurrent(Vector3.zero);

        if (currentCube != null)
        {
            transform.parent = currentCube.transform;
        }
        else
        {
            transform.parent = null;
        }

        if (Input.GetMouseButtonDown(0) && !isMoving)
        {
            Ray mouseRay = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit mouseHit;
            Debug.DrawRay(mouseRay.origin, mouseRay.direction * 10f, Color.red, 1f);
            if (Physics.Raycast(mouseRay, out mouseHit))
            {
                // Walkable exists on the position of mouse
                if (mouseHit.transform.GetComponent<Walkable>() != null)
                {
                    targetCube = mouseHit.transform.GetComponent<Walkable>();

                    // world space axis
                    targetAxis = GameManager.SnapAxis(mouseHit.normal);
                    Debug.Log($"targetAxis: {targetAxis}");

                    SetCurrent(targetAxis);
                    // GetWalkPoint does convert
                    targetWalkpoint = targetCube.GetWalkPoint(targetAxis);

                    // TODO: fix

                    if (currentCube != null && targetCube != null && targetAxis != Vector3.zero) {
                        
                        bool pathFound = Bfs(currentCube, targetCube, currentAxis);
                        if (pathFound)
                        {
                            // AlignPlayer(targetAxis);
                            StartCoroutine(MovePlayer());
                        }
                        else
                        {
                            // Debug.Log($"null object before bfs: {currentCube ?? currentCube}, {targetCube ?? targetCube}, {targetAxis}");
                            Debug.Log("path finding failed");
                            Clear();
                        }
                    }

                }
                // Debug.Log($"hit: {mouseHit.transform.name}");
            }
        }

        // update Debuging UI text
        text.text = "Current Up: " + transform.up + "\nCurrent Cube: " + currentCube + "\nCurrent Axis: " + currentAxis + "\nTarget Axis" + targetAxis;
    }

    void SetCurrent(Vector3 targetAxis)
    {
        // Debug.Log("called set current");
        if (targetAxis == Vector3.zero)
        {
            // Debug.Log("default");
            // use detections on -Y direction
            currentCube = detectedCube[3];
            currentAxis = detectedAxis[3];
            currentWalkpoint = detectedWalkpoint[3];
        }
        else
        {
            for (int i = 0; i < 6; i++)
            {

                if (detectedAxis[i] == Vector3.zero)
                {
                    Debug.Log($"[{i}] {detectedAxis[i]} | case 1: empty axis");
                    continue;
                }
                if (detectedAxis[i] != targetAxis)
                {
                    Debug.Log($"[{i}] {detectedAxis[i]} | case 2: not target axis");
                    continue;
                }

                // cancel if targetaxis is on currentCube, but not currentAxis
                if (detectedCube[i] == currentCube)
                {
                    Debug.Log($"[{i}] {detectedAxis[i]} | case 3: current cube");
                    continue;
                }
                
                currentCube = detectedCube[i];
                // use axis as default axis, because bfs use targetaxis
                // currentAxis = targetAxis;
                Debug.Log($"current Axis: {currentAxis}");
                currentWalkpoint = detectedWalkpoint[i];

                transform.position = currentWalkpoint;

                // targetAxis is not influenced by platform rotation
                AlignPlayer(targetAxis);
                return;
            }
        }
    }

    public void AlignPlayer(Vector3 targetAxis)
    {
        if (currentAxis == Vector3.zero)
        {
            Debug.Log("invalid currentAxis");
            SetCurrent(Vector3.zero);
            return;
        }

        Debug.Log($"align called, prevAxis: {currentAxis}");
        if (currentAxis == targetAxis)
        {
            Debug.Log("same axis as target");
            // no need to rotate
            return;
        }
        // align axis
        transform.rotation *= Quaternion.FromToRotation(transform.up, targetAxis);

        currentAxis = targetAxis;
    }


    public Vector3 GetCurrentWalkpoint()
    {
        return currentWalkpoint;
    }

    /*
        Update detected objects and values 
    */
    // TODO: fix
    public void Detect()
    {
        // Debug.Log("Detect called");
        SetAxes();
        // detect cube first by raycast
        int idx = 0; // 0 to 5

        Vector3 playerRayStart = transform.position + 0.5f * transform.up;
        Vector3 currentPos = transform.position; // player position

        foreach (Vector3 ax in axes)
        {
            Vector3 playerRayDirection = ax; // locally [+x, -x, +y, -y, +z, -z] in player space
            RaycastHit playerHit;
            Ray playerRay = new Ray(playerRayStart, playerRayDirection);

            if (!Physics.Raycast(playerRay, out playerHit, 0.6f))
            { // no hit
                idx++; // player local axis order
                continue;
            }
            else
            { // hit
                Walkable hitCube = playerHit.transform.GetComponent<Walkable>();
                // if (hitCube == null)
                //     Debug.Log("hit cube is null");

                // add detection, use index by player local axis
                detectedCube[idx] = hitCube; // add cube
                detectedAxis[idx] = GameManager.SnapAxis(playerHit.normal); // world space axis, should be converted when using
                detectedWalkpoint[idx] = detectedCube[idx].GetWalkPoint(detectedAxis[idx]); // passing world axis

                idx++;
            }
        }
        // Debug.Log($"{gameObject}:\ndetectedCube: [{detectedCube[0]},{detectedCube[1]},{detectedCube[2]},{detectedCube[3]},{detectedCube[4]},{detectedCube[5]}\ndetectedAxis: [{detectedAxis[0]}, {detectedAxis[1]}, {detectedAxis[2]}, {detectedAxis[3]}, {detectedAxis[4]}, {detectedAxis[5]}]\ndetectedPoints: [{detectedWalkpoint[0]}, {detectedWalkpoint[1]}, {detectedWalkpoint[2]}, {detectedWalkpoint[3]}, {detectedWalkpoint[4]}, {detectedWalkpoint[5]}, ]");

    }

    /*
        Pathfinding with BFS
        Using world axis (converted when getwalkpoint)
    */
    bool Bfs(Walkable startCube, Walkable targetCube, Vector3 axis)
    {
        Debug.Log($"bfs called: given axis is {axis}");
        dist = 0;
        axis = GameManager.SnapAxis(axis);

        Vector3 targetPoint = targetCube.GetWalkPoint(axis);
        
        Vector3 startPoint = startCube.GetWalkPoint(axis);

        currentWalkpoint = currentCube.GetWalkPoint(targetAxis);

        if (targetPoint == Vector3.zero || startPoint == Vector3.zero || startPoint != currentWalkpoint)
        {
            // Debug.Log($"targetPoint: {targetPoint}\nstartpoint: {startPoint}\ncurrentWalkpoint: {currentWalkpoint}");
            return false;
        }
        // DEBUG PRINT

        // Debug.Log($"BFS DEBUG\ncurrentWalkpoint is set to {currentWalkpoint}\nstart walkpoint at {startPoint}\ntarget walkpoint at {targetWalkpoint}\naxis is {axis}");

        Queue<(Walkable, Vector3, int)> q = new Queue<(Walkable, Vector3, int)>(); // position, axis, distance

        q.Enqueue((startCube, axis, 0));

        visited.Add(startCube);

        while (q.Count != 0)
        {
            Walkable node;
            (node, axis, dist) = q.Dequeue();
            Debug.Log($"{node}, {axis}, {dist}");

            Vector3 point = node.GetWalkPoint(axis);

            if (point == targetPoint)
            {
                // Debug.Log($"arrived at target {targetCube}, {targetPoint}. Stopping search");
                Backtrace();
                return true;
            }

            foreach (Walkable adj in node.adjacentCubes)
            {
                if (adj == null) continue;
                Vector3 adjPoint = adj.GetWalkPoint(axis);

                if (adjPoint != Vector3.zero)
                {
                    if (!visited.Contains(adj))
                    {
                        q.Enqueue((adj, axis, dist + 1));
                        visited.Add(adj);
                        predecessor.TryAdd(adjPoint, point);
                    }
                }
                else
                {
                    // UnityEditor.EditorApplication.isPlaying = false;
                }
            }
        }

        // default
        return false;
    }

    void Backtrace()
    {
        Vector3 current = targetWalkpoint;

        while (predecessor.ContainsKey(current))
        {
            shortestPath.Add(current);
            current = predecessor[current];
        }

        shortestPath.Add(current);
        shortestPath.Reverse();
    }

    IEnumerator MovePlayer()
    {
        isMoving = true;
        foreach (Vector3 point in shortestPath)
        {
            // transform.position = point;
            while (Vector3.Distance(transform.position, point) > 0.01f)
            {
                transform.position = Vector3.MoveTowards(transform.position, point, Time.deltaTime * moveSpeed * 10);
                currentWalkpoint = point;
                yield return null;
            }
        }
        isMoving = false;
        Clear();
    }

    public void Clear()
    {
        Debug.Log("clearing...");
        visited.Clear();
        predecessor.Clear();
        shortestPath.Clear();
        targetWalkpoint = Vector3.zero;
        targetCube = null;

        // currentCube = null;
        for (int i = 0; i < 6; i++)
        {
            detectedCube[i] = null;
            detectedAxis[i] = Vector3.zero;
            detectedWalkpoint[i] = Vector3.zero;
        }
    }

}
