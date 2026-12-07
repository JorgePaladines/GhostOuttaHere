using UnityEngine;

public class PauseBehavior : MonoBehaviour
{
    public void OnPause()
    {
        Time.timeScale = 0f;
    }

    public void OnResume()
    {
        Time.timeScale = 1f;
    }
}
