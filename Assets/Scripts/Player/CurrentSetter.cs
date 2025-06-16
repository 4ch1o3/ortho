using UnityEngine;

public class CurrentSetter : MonoBehaviour
{
    Walkable cube;
    Vector3 axis;
    Walkpoint point;

    public Detector detector;
    public PlayerController player;

    public void SelectCurrent(Target target)
    {
        // DEFAULT CASE
        if (target == null)
        {
            player.currentCube = detector.detectedCube[3];
            player.currentAxis = new Vector3(0, 1, 0);
            player.currentPoint = detector.detectedPoint[3];
        }
        else
        {
            // GET AXIS(LOCAL POINT) OF TARGET
            // FIND IF A DETECTION ALIGNS WITH THE TARGET
            // IF TRUE SET INDEX 
        }
    }
}