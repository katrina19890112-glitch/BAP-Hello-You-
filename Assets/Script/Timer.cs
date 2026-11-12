using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    private TMP_Text timerText;
    public float currentTime = 10f;

    void Start()
    {
        timerText = gameObject.GetComponent<TMP_Text>();
    }

    void Update()
    {
        int minutes = Mathf.FloorToInt(currentTime / 60);
        int seconds = Mathf.FloorToInt(currentTime % 60);
        if (currentTime > 1)
        {
            currentTime -= Time.deltaTime;
        }

        timerText.text = string.Format("{0:00}:{01:00}", minutes, seconds);
    }
}
