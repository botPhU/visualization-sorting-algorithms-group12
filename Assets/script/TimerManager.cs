using UnityEngine;
using TMPro;
using System.Diagnostics;

public class TimerManager : MonoBehaviour
{
    public TextMeshProUGUI timerText; // gán trên Inspector
    private Stopwatch stopwatch;
    private bool isRunning = false;

    void Start()
    {
        stopwatch = new Stopwatch();
        UpdateText(0);
    }

    void Update()
    {
        if (isRunning && timerText != null)
        {
            float t = (float)stopwatch.Elapsed.TotalSeconds;
            UpdateText(t);
        }
    }

    public void StartTimer()
    {
        stopwatch.Reset();
        stopwatch.Start();
        isRunning = true;
    }

    public void StopTimer()
    {
        stopwatch.Stop();
        isRunning = false;
        float elapsed = (float)stopwatch.Elapsed.TotalSeconds;
        UpdateText(elapsed);
    }

    public void ResetTimer()
    {
        stopwatch.Reset();
        isRunning = false;
        UpdateText(0);
    }

    private void UpdateText(float time)
    {
        if (timerText != null)
            timerText.text = $" Thời gian: {time:F2} giây";
    }
}
