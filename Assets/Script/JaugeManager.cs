using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Ink.Runtime;
using System;

public class JaugeManager : MonoBehaviour
{
    public enum JaugeMode { Normal = 0, Coeur = 1 }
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

    [Header("Mode")]
    [SerializeField] private JaugeMode mode = JaugeMode.Normal;
    [SerializeField] private GameObject normalRoot;

    [Header("Coeur")]
    public GameObject CoeurContainer;
    [SerializeField] private Image[] hearts;          // coeurs
    [SerializeField] private Color heartOff = new Color32(68, 82, 125, 171);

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
    public Animator Anim;

    private Jauge jauge;
    [Header("Le double")]
    public GameObject Double;
    public GameObject UIDouble;
    public Animator DoubleAnim;

    [Header("Le Bar")]
    public int Drink = 0;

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

    public void DivideJauge()
    {
        UIDouble.SetActive(true);
        Double.SetActive(true);
        Anim.SetTrigger("JaugeDivide");
        DoubleAnim.SetTrigger("JaugeDvide2");
    }

    public void SetMode(int m)
    {
        mode = (JaugeMode)m;
        Refresh();
    }

    private void RefreshNormal()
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

        yield return new WaitForSeconds(2f);
        SceneFader.Load("LevelSelector");

        jauge.Reset();
        Refresh();
    }


    private void Refresh()
    {
        bool coeur = mode == JaugeMode.Coeur;
        if (normalRoot != null) normalRoot.SetActive(!coeur);
        if (CoeurContainer != null) CoeurContainer.SetActive(coeur);

        if (uiImage != null) uiImage.enabled = !coeur;

        if (coeur) { RefreshCoeur(); HideAllFaces(); }
        else RefreshNormal();

        if (jauge.State == States.Angry)
            StartCoroutine(Defaite());
    }

    private void HideAllFaces()
    {
        Happy.SetActive(false);
        Simp.SetActive(false);
        Sad.SetActive(false);
        Sadness.SetActive(false);
        Angry.SetActive(false);
    }

    private void RefreshCoeur()
    {
        for (int i = 0; i < hearts.Length; i++)
            hearts[i].color = i < jauge.Value ? Color.white : heartOff;
    }

    public void Boisson(int mélange)
    {
        Drink += mélange;
    }

    public void servir()
    {
        ChangeValue(Drink);
        Drink = 0;
    }
}