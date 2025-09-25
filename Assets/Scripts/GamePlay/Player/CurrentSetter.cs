using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CurrentSetter : MonoBehaviour
{
    public Detector detector;
    public PlayerController player;
    public PlayerMover mover;
    Pathfinder pathfinder;

    void Start()
    {
        pathfinder = player.GetComponent<Pathfinder>();
    }
    
    public void SelectCurrent(Target target)
    {
        detector.Detect();
        // print("SelectCurrent called");
        // DEFAULT CASE

        if (target == null)
        {
            player.currentCube = detector.detectedCube[3];
            player.currentAxis = detector.detectedAxis[3];

            // TODO: ALIGN AXIS WHEN ROTATED
            if (player.currentCube == null)
            {
                Debug.Log($"[{detector.detectedCube[0]}, {detector.detectedCube[1]}, {detector.detectedCube[2]}, {detector.detectedCube[3]}, {detector.detectedCube[4]}, {detector.detectedCube[5]} ]");
                EditorApplication.isPaused = true;
            }
            Vector3 cubeLocalAxis = player.currentCube.transform.InverseTransformDirection(player.currentAxis);

            player.currentPoint = player.currentCube.GetPoint(cubeLocalAxis);

            Debug.Log($"currentcube: {player.currentCube}");
        }

        else
        {
            // GET AXIS(LOCAL POINT) OF TARGET
            // FIND IF A DETECTION ALIGNS WITH THE TARGET
            // IF TRUE SET INDEX 
            for (int i = 0; i < 6; i++)
            {
                Vector3 axis = detector.detectedAxis[i];
                if (axis == target.axis && player.currentCube != target.cube)
                {
                    player.currentCube = detector.detectedCube[i];

                    // ROTATE FIRST AND UPDATE CURRENT AXIS
                    mover.AlignToTarget();

                    // WORLD
                    player.currentAxis = detector.detectedAxis[i];

                    Vector3 localAxis = transform.InverseTransformDirection(player.currentAxis);
                    // GET POINT IN WALKABLE-LOCAL SPACE
                    player.currentPoint = player.currentCube.GetPoint(localAxis);

                    if (player.currentPoint != null)
                    {
                        // MOVE TO NEW CURRENT POSITION
                        player.transform.position = player.currentPoint.worldPosition;
                    }


                }
            }
        }
    }
}