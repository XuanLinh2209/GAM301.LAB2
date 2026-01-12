using UnityEngine;

public class FrameRateManager : MonoBehaviour
{
    void Start()
    {
        Application.targetFrameRate = 60; // Giới hạn FPS
        QualitySettings.vSyncCount = 0;    // Tắt VSync
    }
}
