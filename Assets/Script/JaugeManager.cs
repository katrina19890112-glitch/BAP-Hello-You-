using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Ink.Runtime;

public class JaugeManager : MonoBehaviour
{
    private enum States
    {
        Sadness = 0,
        Sad = 1,
        Simp = 2,
        Happy = 3,
    }

    [Header("Jauge Variables")]
    [SerializeField] private int startingJauge = 1;

    private class Jauge
    {
        public const int Min = (int)States.Sadness;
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
    public GameObject smile;
    public GameObject simp;
    public GameObject bad;

    private Jauge jauge;
    private bool defaite = false;

    void Awake()
    {
        jauge = new Jauge(startingJauge);
    }

    void OnEnable()
    {
        InkDialogueManager.OnCreateStory += BindInkFunctions;
    }

    void OnDisable()
    {
        InkDialogueManager.OnCreateStory -= BindInkFunctions;
    }

    private void BindInkFunctions(Story story)
    {
        story.BindExternalFunction("BonneRep", BonneRep, false);
        story.BindExternalFunction("MauvaiseRep", MauvaiseRep, false);
        story.BindExternalFunction<int>("SetComfortThisPNJ", InialiseComfort, false);
    }

    void Start()
    {
        Refresh();
    }

    public void BonneRep()
    {
        jauge.Add(-1);
        Refresh();
        Debug.Log("BonneRep called, jauge value: " + jauge.Value);
    }

    public void MauvaiseRep()
    {
        jauge.Add(-1);
        Refresh();
        Debug.Log("MauvaiseRep called, jauge value: " + jauge.Value);
    }

    public void InialiseComfort(int comfort)
    {
        startingJauge = comfort;
        Refresh();
        Debug.Log("Default comfort pour cette PNJ est" + jauge.Value);
    }

    private void Refresh()
    {
        switch (jauge.State)
        {
            case States.Happy:
                uiImage.color = new Color(0f, 0.5f, 0f, 1f);
                SetFace(smile);
                break;
            case States.Simp:
                uiImage.color = new Color(1f, 1f, 0f, 1f);
                SetFace(simp);
                break;
            case States.Sad:
                uiImage.color = new Color(1f, 0.5f, 0f, 1f);
                SetFace(bad);
                break;
            case States.Sadness:
                uiImage.color = new Color(1f, 0f, 0f, 1f);
                SetFace(bad);
                StartCoroutine(Defaite());
                break;
        }
    }

    private void SetFace(GameObject face)
    {
        smile.SetActive(face == smile);
        simp.SetActive(face == simp);
        bad.SetActive(face == bad);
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