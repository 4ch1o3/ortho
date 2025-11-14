#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

public class Detector : MonoBehaviour
{
    public PlayerController player;
    public PlayerMover mover;
    public CurrentSetter currentSetter;

    Vector3[] currentLocalAxes = new Vector3[6];

    [Header("Detection")]
    public Walkable[] detectedCube = new Walkable[6]; // default: null
    /// <summary>
    /// Stores world-space direction axis by detected *world* normal.
    /// Each index corresponds to directions of player local space.
    /// </summary>
    public Vector3[] detectedAxis = new Vector3[6]; // default: Vector3.zero
    public Walkpoint[] detectedPoint = new Walkpoint[6]; // default: null

    bool isAllNull = true;

    
    /// <summary>
    /// Initialize player's axis space with 
    /// </summary>
    void GetLocalAxes()
    {
        if (player.axes == null) return;

        else
        {
            for (int i = 0; i < 6; i++)
            {
                currentLocalAxes[i] = transform.TransformDirection(player.axes[i]);
            }
        }
    }

    public void Detect()
    {
        ResetDetection();
        GetLocalAxes();

        Vector3 playerRayStart = transform.position + 0.5f * transform.up;

        for (int i = 0; i < 6; i++)
        {
            Vector3 playerRayDir = currentLocalAxes[i];

            RaycastHit playerHit;
            Ray playerRay = new Ray(playerRayStart, playerRayDir);

            // HIT
            if (Physics.Raycast(playerRay, out playerHit, 0.51f))
            {
                Walkable hitCube = playerHit.transform.GetComponent<Walkable>();

                if (hitCube == null) continue;

                isAllNull = false;
                detectedCube[i] = hitCube;

                // STORE WORLD SPACE
                detectedAxis[i] = AxisManager.SnapAxis(playerHit.normal);

                Vector3 localAxis = detectedCube[i].transform.InverseTransformDirection(detectedAxis[i]);
                detectedPoint[i] = detectedCube[i].GetPoint(localAxis);
            }

            // NO HIT BY PLAYER RAY
            else
            {
                // Debug.LogWarning($"Player Ray cannot detect anything in axis {i}");
            }

        }

        if (isAllNull)
        {
            Debug.LogWarning("Detection are all null");
            #if UNITY_EDITOR
            EditorApplication.isPlaying = false;
            #endif
        }
    }

    void ResetDetection()
    {
        // print("reset");
        for (int i = 0; i < 6; i++)
        {
            detectedCube[i] = null;
            detectedAxis[i] = default;
            detectedPoint[i] = null;
        }
    }    

}