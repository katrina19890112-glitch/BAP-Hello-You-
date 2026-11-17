using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Ink.Runtime;

public class JaugeManager : MonoBehaviour
{
    private enum States
    {
        Angry = 0,
        Sadness = 1,
        Sad = 2,
        Simp = 3,
        Happy = 4,
    }

    [Header("Jauge Variables")]
    [SerializeField] private int startingJauge = 3;

    private class Jauge
    {
        public const int Min = (int)States.Angry;
        public const int Max = (int)States.Happy;

        private readonly int startValue;
        public int Value { get; private set; }
        public States State => (States)Mathf.Clamp(Value, Min, Max);

        public Jauge(int start)
        {
            startValue = Mathf.Clamp(start, Min, Max);
            Value = startValue;
        }

        public void Add(int amount)
        {
            Value = Mathf.Clamp(Value + amount, Min, Max);
        }

        public void Reset()
        {
            Value = startValue;
        }
    }

    [Header("UI")]
    public Image uiImage;
    public GameObject Angry;
    public GameObject Sadness;
    public GameObject Sad;
    public GameObject Simp;
    public GameObject Happy;

    private Jauge jauge;
    private bool defaite = false;

    void Awake()
    {
        jauge = new Jauge(startingJauge);
    }

    void Start()
    {
        Refresh();
    }

    public void ChangeValue(int comfortChange)
    {
        jauge.Add(comfortChange);
        Refresh();
        Debug.Log("comfort value changed, jauge value: " + jauge.Value);
    }

    public void InialiseComfort(int comfort)
    {
        startingJauge = comfort;
        jauge = new Jauge(comfort);
        Refresh();
        Debug.Log("Default comfort pour cette PNJ est" + jauge.Value);
    }

    private void Refresh()
    {
        switch (jauge.State)
        {
            case States.Happy:
                uiImage.color = new Color(0f, 0.5f, 0f, 1f);
                SetFace(Happy);
                break;
            case States.Simp:
                uiImage.color = new Color(0f, 0.5f, 0f, 1f);
                SetFace(Simp);
                break;
            case States.Sad:
                uiImage.color = new Color(1f, 1f, 0f, 1f);
                SetFace(Sad);
                break;
            case States.Sadness:
                uiImage.color = new Color(1f, 0.5f, 0f, 1f);
                SetFace(Sadness);
                break;
            case States.Angry:
                uiImage.color = new Color(1f, 0f, 0f, 1f);
                SetFace(Angry);
                StartCoroutine(Defaite());
                break;
        }
    }

    private void SetFace(GameObject face)
    {
        Happy.SetActive(face == Happy);
        Simp.SetActive(face == Simp);
        Sad.SetActive(face == Sad);
        Sadness.SetActive(face == Sadness);
        Angry.SetActive(face == Angry);
    }

    private IEnumerator Defaite()
    {
        defaite = true;

        yield return new WaitForSeconds(2f);

        jauge.Reset();
        defaite = false;
        Refresh();
    }
}