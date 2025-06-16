using UnityEngine;
using TMPro;

public class PlayerController : MonoBehaviour
{
    public static PlayerController instance;

    [SerializeField]
    public Detector detector;
    public PlayerMover mover;
    public CurrentSetter currentSetter;

    public Walkable currentCube;
    public Vector3 currentAxis;
    public Walkpoint currentPoint;
    // Vector3 currentPoint;


    public bool isMoving = false;

    public Vector3[] axes;

    public TMP_Text text;

    public void SetAxes()
    {
        axes = new Vector3[] {
            Vector3.right, -Vector3.right,
            Vector3.up, -Vector3.up,
            Vector3.forward, -Vector3.forward
        };
    }

    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
        }


        // text = GameObject.Find("AngleUI").GetComponent<TMP_Text>();
        SetAxes(); // set player local axis system
    }

    void Start()
    {
        Vector3 initialPosition = transform.position;
        transform.position = initialPosition; // init
        detector.Detect();
        currentSetter.SelectCurrent(null);
    }

    void Update()
    {
        if (GameManager.isPlatformRotating || GameManager.isPlayerMoving) return;

        detector.Detect();

        if (currentCube != null && currentAxis != Vector3.zero)
        {
            Walkpoint newPoint = currentCube.GetPoint(currentAxis);
            if (newPoint != null)
            {
                currentPoint = newPoint;
            }
        }
        
        if (currentCube == null)
        {
            currentSetter.SelectCurrent(null);
        }
    }

    public Walkpoint GetCurrentWalkpoint()
    {
        return currentPoint;
    }

    private bool IsCurrentCubeValid()
    {
        for (int i = 0; i < 6; i++)
        {
            if (detector.detectedCube[i] == currentCube)
                return true;
        }
        return false;
    }
}
