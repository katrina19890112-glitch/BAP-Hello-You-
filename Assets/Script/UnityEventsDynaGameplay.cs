using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class UnityEventsDynaGameplay : MonoBehaviour
{
    [Header("Objets à afficher")]
    public GameObject zoomPrefab;
    public GameObject timerPrefab;
    public GameObject rythmePrefab;
    public JaugeManager Jauge;

    [Header("Réglages Timer")]
    public float timerDuration = 30f;  

    [Header("Events")]
    public UnityEvent onZoom;
    public UnityEvent onTimer;
    public UnityEvent onRythme;
    public UnityEvent onJauge;
    public UnityEvent onJaugeRe;

    void Start()
    {
        onZoom.AddListener(() => zoomPrefab.SetActive(true));
        onTimer.AddListener(ShowTimerObject);
        onJauge.AddListener(Jauge.DivideJauge);
        onJaugeRe.AddListener(Jauge.MergeJauge);
        onRythme.AddListener(() => rythmePrefab.SetActive(true));
    }

    void ShowTimerObject()
    {
        timerPrefab.SetActive(true);

        Timer timer = timerPrefab.GetComponent<Timer>();
        if (timer != null)
            timer.ActivateTimer(timerDuration);
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.digit1Key.wasPressedThisFrame) onZoom.Invoke();
        if (Keyboard.current.digit2Key.wasPressedThisFrame) onTimer.Invoke();
        if (Keyboard.current.digit3Key.wasPressedThisFrame) onRythme.Invoke();
        if (Keyboard.current.digit4Key.wasPressedThisFrame) onJauge.Invoke();
        if (Keyboard.current.digit5Key.wasPressedThisFrame) onJaugeRe.Invoke();
    }

    public void ShowZoom()   => onZoom.Invoke();
    public void ShowTimer()  => onTimer.Invoke();
    public void ShowRythme() => onRythme.Invoke();
    public void ShowJauge() => onJauge.Invoke();
    public void MaskJauge() => onJaugeRe.Invoke();
}