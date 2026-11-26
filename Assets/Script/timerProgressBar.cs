using System;
using UnityEngine;
using UnityEngine.UI;

public class TimerProgressBar : MonoBehaviour
{
    [SerializeField] private Image fillImage;

    private float duration;
    private float remaining;
    private bool isRunning;
    private bool RempliUpdate; // déplacé ici

    public event Action OnTimerEnd;

    public float Remaining => remaining;
    public bool IsRunning => isRunning;

    public void StartTimer(float seconds, bool Rempli)
    {
        duration = Mathf.Max(0.01f, seconds);
        remaining = duration;
        isRunning = true;
        if(Rempli)
        {
            fillImage.fillAmount = 1f;
            RempliUpdate = true;
        }
        else
        {
            fillImage.fillAmount = 0f;
            RempliUpdate = false;
        }
    }

    private void Update()
    {
        if (!isRunning) return;

        remaining -= Time.deltaTime;
        if(RempliUpdate)
        {
            fillImage.fillAmount = Mathf.Clamp01(remaining / duration);
        }
        else
        {
            fillImage.fillAmount = Mathf.Clamp01(1 - remaining / duration);
        }

        if (remaining <= 0f)
        {
            isRunning = false;
            remaining = 0f;
            OnTimerEnd?.Invoke();
        }
    }
    public void StartTimer20()
    {
        StartTimer(10, true);
    }
    public void StartTimer20R()
    {
        StartTimer(10, false);
    }
}