using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using TMPro;

public class PlayerController : MonoBehaviour
{
    public static PlayerController instance;

    [SerializeField]
    public SurroundDetector detector;
    public PlayerMover mover;
    public CurrentPosManager currentSetter;

    public Vector3 currentPoint;
    public Walkable currentCube;
    public Vector3 currentAxis;
    // Vector3 currentPoint;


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
        if (instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
        }


        text = GameObject.Find("AngleUI").GetComponent<TMP_Text>();
        SetAxes(); // set player local axis system
        Vector3 initialPosition = transform.position;
        transform.position = initialPosition; // init
        detector.Detect();
        currentSetter.SelectDetection(null);
    }

    void Update()
    {
        if (GameManager.isPlatformRotating || GameManager.isPlayerMoving) return;

        detector.Reset();
        detector.Detect();

        if (currentCube != null && currentAxis != Vector3.zero)
        {
            Vector3 newPoint = currentCube.GetWalkPoint(currentAxis);
            if (newPoint != Vector3.zero)
            {
                currentPoint = newPoint; // currentPoint 변수 직접 업데이트
            }
        }
        
        if (currentCube == null)
        {
            currentSetter.SelectDetection(null);
        }
    }

    public Vector3 GetCurrentWalkpoint()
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
