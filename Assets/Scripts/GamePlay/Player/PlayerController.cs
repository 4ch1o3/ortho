using UnityEngine;
using TMPro;
using System;
using UnityEditor;

public class PlayerController : MonoBehaviour
{
    public static PlayerController instance;

    [Header("Components")]
    [SerializeField]
    public Detector detector;
    public PlayerMover mover;
    public CurrentSetter currentSetter;

    [Header("Current Position Info")]
    public Walkable currentCube;
    public Vector3 currentAxis;
    public Walkpoint currentPoint;
    // Vector3 currentPoint;

    [Header("Status")]
    public bool isMoving = false;

    public Vector3[] axes;

    public TMP_Text text;
    public Animator animator;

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
        animator = GetComponent<Animator>();
        animator.SetBool("isWalking", false);
        if (instance != null)
        {
            Debug.Log("[PlayerController] playercontroller is not null, destroying");
            Destroy(gameObject);
        }
        else
        {
            instance = this;
        }


        SetAxes(); // set player local axis system

    }

    void Start()
    {
        Vector3 initialPosition = transform.position;
        transform.position = initialPosition; // init
        detector.Detect();
        currentSetter.SelectCurrent();
    }

    void Update()
    {
        // if not testing
        // text.text = $"transform.up: {transform.up}\ntransform.fw: {transform.forward}";
        if (GameManager.instance.isPlatformRotating || GameManager.instance.isPlayerMoving)
        {
            // print($"{GameManager.instance.isPlatformRotating}, {GameManager.instance.isPlayerMoving}");
            return;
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

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("[PlayerController] trigger");
        if (other.gameObject.CompareTag("Deadzone"))
        {
            Debug.Log("Deadzone detected");
            GameManager.instance.EndGame();
        }        
    }
    void OnDrawGizmos()
    {
        if (EditorApplication.isPlaying)
        {
            try
            {

                Gizmos.color = Color.white;
                if (currentPoint != null)
                {
                    Gizmos.DrawSphere(currentPoint.worldPosition, 0.2f);
                    Gizmos.color = Color.yellow;
                    Gizmos.DrawCube(currentCube.transform.position, Vector3.one);
                }

                Gizmos.DrawWireCube(currentCube.transform.position, Vector3.one);
                Gizmos.DrawLine(currentCube.transform.position, currentAxis * 1.2f + currentCube.transform.position);

            }
            catch (NullReferenceException)
            {
                // 
            }
        }
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(gameObject.transform.position + gameObject.transform.up * 1.5f, gameObject.transform.position + gameObject.transform.forward + gameObject.transform.up * 1.5f);
    }
}
