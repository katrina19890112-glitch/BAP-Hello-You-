using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class Timer : MonoBehaviour
{
    private TMP_Text timerText;
    public float currentTime = 10f;
    public bool TimerActive = false;

    void Start()
    {
        timerText = gameObject.GetComponent<TMP_Text>();
        timerText.text = string.Format("");
    }

    public void ActivateTimer(float TimerValeur)
    {
        currentTime = TimerValeur;
        TimerActive = true;
    }

    void Update()
    {
        if(TimerActive == true)
        {
            int minutes = Mathf.FloorToInt(currentTime / 60);
            int seconds = Mathf.FloorToInt(currentTime % 60);
            if (currentTime > 1)
            {
                currentTime -= Time.deltaTime; 
            }
            else
            {
                TimerActive = false;
                timerText.text = "BYE BYE !";
                StartCoroutine(changement());
            }

        timerText.text = string.Format("{0:00}:{01:00}", minutes, seconds);
        }
    }

    IEnumerator changement()
    {
        Debug.Log("Time Out LOSEEEEEEEEEER, BYE BYE !!!");
        yield return new WaitForSeconds(2);
        SceneManager.LoadScene("LevelSelector");
    }
}
    

