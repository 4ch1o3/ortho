using UnityEngine;

public class TitleSceneController : MonoBehaviour
{
    TitleSceneController instance;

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
        Time.timeScale = 1f;
    }
}