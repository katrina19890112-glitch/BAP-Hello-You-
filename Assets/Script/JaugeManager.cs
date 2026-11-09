using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Ink.Runtime;

public class JaugeManager : MonoBehaviour
{
    private enum States
    {
        Lose = -3,
        Sadness = -2,
        Sad = -1,
        Simp = 0,
        Happy = 1,
        HappyFull = 2
    }

    [Header("Jauge Variables")]
    [SerializeField] private int startingJauge = 0;

    private class Jauge
    {
        public const int Min = (int)States.Lose;
        public const int Max = (int)States.HappyFull;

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
    public GameObject lose;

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
    }

    void Start()
    {
        lose.SetActive(false);
        Refresh();
    }

    public void BonneRep()
    {
        Refresh();
        Debug.Log("BonneRep called, jauge value: " + jauge.Value);
    }

    public void MauvaiseRep()
    {
        jauge.Add(-1);
        Refresh();
        Debug.Log("MauvaiseRep called, jauge value: " + jauge.Value);
    }

    private void Refresh()
    {
        switch (jauge.State)
        {
            case States.HappyFull:
                uiImage.color = new Color(0f, 1f, 0f, 1f);
                SetFace(smile);
                break;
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
                break;
            case States.Lose:
                if (!defaite)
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
        lose.SetActive(true);

        yield return new WaitForSeconds(2f);

        jauge.Reset();
        lose.SetActive(false);
        defaite = false;
        Refresh();
    }
}