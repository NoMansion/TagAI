using UnityEngine;

public class TimeManager : MonoBehaviour
{
    public float desiredTimeScale = 1f;
    public int targetFPS = 60;

    void Start()
    {
        Time.timeScale = desiredTimeScale;
        Application.targetFrameRate = targetFPS;
        QualitySettings.vSyncCount = 0; // Important: this makes targetFrameRate take effect

        Debug.Log($"Time.timeScale = {Time.timeScale}, targetFrameRate = {Application.targetFrameRate}");
    }
}
