using UnityEngine;

public class MouseHitIndicator : MonoBehaviour
{
    public GameObject indicatorPrefab;
    public float indicatorDuration = 1f;

    void Update()
    {
        if (Input.GetMouseButtonDown(0)) // Left mouse button click
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit)) // For 3D
            {
                GameObject indicator = Instantiate(indicatorPrefab, hit.point, Quaternion.identity);
                Destroy(indicator, indicatorDuration);
            }
            
        }
    }
}