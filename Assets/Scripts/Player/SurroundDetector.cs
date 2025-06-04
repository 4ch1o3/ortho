using UnityEngine;

public class SurroundDetector : MonoBehaviour
{
    public PlayerController player;

    public Walkable[] detectedCube = new Walkable[6];

    public Vector3[] detectedAxis = new Vector3[6];
    public Vector3[] detectedWalkpoint = new Vector3[6];

    public CurrentPosManager currentSetter;



    public void Detect()
    {
        int idx = 0;

        Vector3 playerRayStart = transform.position + 0.5f * transform.up;

        if (player.axes == null) return;
        else
        {

            foreach (Vector3 ax in player.axes)
            {
                Vector3 playerRayDirection = ax; // locally [+x, -x, +y, -y, +z, -z] in player space
                RaycastHit playerHit;
                Ray playerRay = new Ray(playerRayStart, playerRayDirection);

                if (!Physics.Raycast(playerRay, out playerHit, 0.51f))
                { // no hit
                    idx++; // player local axis order
                    continue;
                }
                else
                { // hit
                    Walkable hitCube = playerHit.transform.GetComponent<Walkable>();

                    detectedCube[idx] = hitCube; // add cube
                    detectedAxis[idx] = AxisManager.SnapAxis(playerHit.normal); // world space axis, should be converted when using
                    detectedWalkpoint[idx] = detectedCube[idx].GetWalkPoint(detectedAxis[idx]); // passing world axis

                    idx++;
                }
            }
        }
        currentSetter.SelectDetection(null);
    }

    public void Reset()
    {
        for (int i = 0; i < 6; i++)
        {
            detectedCube[i] = null;
            detectedAxis[i] = Vector3.zero;
            detectedWalkpoint[i] = Vector3.zero;
        }
    }
    
    void OnDrawGizmos()
    {
        for (int i = 0; i < 6; i++) {
            if (detectedWalkpoint[i] != default)
            {
                if (i < 2) Gizmos.color = Color.magenta;
                else if (i > 3) Gizmos.color = Color.cyan;
                else Gizmos.color = Color.green;
                Gizmos.DrawSphere(detectedWalkpoint[i], 0.2f);

            }
        }
        for (int i = 0; i < 6; i++) {
            if (detectedCube[i] != null)
            {
                if (i < 2) Gizmos.color = Color.magenta;
                else if (i > 3) Gizmos.color = Color.cyan;
                else Gizmos.color = Color.green;
                Gizmos.DrawWireCube(detectedCube[i].transform.position, Vector3.one);

            }
        }
    }
}