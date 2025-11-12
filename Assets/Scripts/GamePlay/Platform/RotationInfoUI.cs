using UnityEngine;
using UnityEngine.Animations;

public class RotationInfoUI : MonoBehaviour
{

    void Awake()
    {
        transform.position = transform.parent.transform.position + new Vector3(-3, 2, 1);
        transform.rotation = new Quaternion(0.5f, 0.5f, -0.5f, 0.5f);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += new Vector3(0, 0.01f * Mathf.Sin(2f* Time.fixedTime), 0);         
    }
}
