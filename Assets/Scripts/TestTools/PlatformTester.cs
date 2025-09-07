using System.Collections;
using UnityEngine;

public class PlatformTester : MonoBehaviour
{
    public Platform platform;
    private Quaternion prevRotation;
    // int index = 21;

    void Start()
    {
        prevRotation = platform.transform.rotation;
    }

    void Update()
    {
        // prevRotation과 현재 rotation 사이 각도 계산
        float angle = Quaternion.Angle(prevRotation, platform.transform.rotation);

        // 90도 이상 회전했으면
        if (Mathf.Abs(angle) >= 90f - 0.1f) // 오차 허용
        {
            prevRotation = platform.transform.rotation;
            StartCoroutine(GetRotationQuaternion());
        }
    }

    IEnumerator GetRotationQuaternion()
    {
        Debug.Log("Quaternion: " + platform.transform.rotation);
        // ScreenCapture.CaptureScreenshot($"Screenshots/{index++}-{platform.transform.rotation}-{platform.transform.rotation.eulerAngles}.png");
        yield break;
    }
}
