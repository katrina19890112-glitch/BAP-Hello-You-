using System.Collections;
using UnityEngine;
using UnityEngine.UI;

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
    [SerializeField] private Image[] hearts;
    [SerializeField] private Color heartOff = new Color32(68, 82, 125, 171);

    [Header("Son")]
    [SerializeField] private AudioSource audioSource;
    public AudioClip NotValid;
    public AudioClip Valid;

    [Header("UI")]
    public Image uiImage;
    public GameObject Angry;
    public GameObject Sadness;
    public GameObject Sad;
    public GameObject Simp;
    public GameObject Happy;
    public Animator Anim;

    [Header("Le double")]
    public GameObject Double;
    public GameObject UIDouble;
    public Animator DoubleAnim;

    [Header("Animation inverse")]
    [SerializeField] private string mergeTrigger = "JaugeMerge";
    [SerializeField] private string mergeTriggerDouble = "JaugeMerge2";
    [SerializeField] private float mergeDuration = 1f;

private Coroutine mergeRoutine;

    [Header("Le Bar")]
    public int Drink = 0;

    private Jauge jauge;
    private bool isDefeated = false; 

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

    void Awake()
    {
        jauge = new Jauge(startingJauge);
        
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    void Start()
    {
        Refresh();
    }

    public void ChangeValue(int comfortChange)
    {
        if (audioSource != null)
        {
            if (comfortChange > 0 && Valid != null) 
                audioSource.PlayOneShot(Valid);
            else if (comfortChange < 0 && NotValid != null) 
                audioSource.PlayOneShot(NotValid);
        }

        jauge.Add(comfortChange);
        Refresh();
        Debug.Log("Comfort value changed, jauge value: " + jauge.Value);
    }

    public void InitialiseComfort(int comfort)
    {
        startingJauge = comfort;
        jauge = new Jauge(comfort);
        isDefeated = false;
        Refresh();
        Debug.Log("Default comfort pour ce PNJ est : " + jauge.Value);
    }

    public void DivideJauge()
    {
        if (UIDouble != null) UIDouble.SetActive(true);
        if (Double != null) Double.SetActive(true);
        if (Anim != null) Anim.SetTrigger("JaugeDivide");
        if (DoubleAnim != null) DoubleAnim.SetTrigger("JaugeDivide2");
    }


    public void MergeJauge()
    {
        if (mergeRoutine != null) return;
        if (Double == null || !Double.activeSelf) return;

        mergeRoutine = StartCoroutine(MergeJaugeRoutine());
    }

    private IEnumerator MergeJaugeRoutine()
    {
        if (Anim != null) Anim.SetTrigger(mergeTrigger);
        if (DoubleAnim != null) DoubleAnim.SetTrigger(mergeTriggerDouble);

        yield return new WaitForSeconds(mergeDuration);

        if (Double != null) Double.SetActive(false);
        if (UIDouble != null) UIDouble.SetActive(false);

        mergeRoutine = null;
    }

    public void SetMode(int m)
    {
        if (System.Enum.IsDefined(typeof(JaugeMode), m))
        {
            mode = (JaugeMode)m;
            Refresh();
        }
    }

    private void Refresh()
    {
        bool isCoeur = (mode == JaugeMode.Coeur);
        
        if (normalRoot != null) normalRoot.SetActive(!isCoeur);
        if (CoeurContainer != null) CoeurContainer.SetActive(isCoeur);
        if (uiImage != null) uiImage.enabled = !isCoeur;

        if (isCoeur) 
        { 
            RefreshCoeur(); 
            HideAllFaces(); 
        }
        else 
        {
            RefreshNormal();
        }

        if (jauge.State == States.Angry && !isDefeated)
        {
            StartCoroutine(Defaite());
        }
    }

    private void RefreshNormal()
    {
        if (uiImage == null) return;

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

    private void SetFace(GameObject activeFace)
    {
        if (Happy != null) Happy.SetActive(activeFace == Happy);
        if (Simp != null) Simp.SetActive(activeFace == Simp);
        if (Sad != null) Sad.SetActive(activeFace == Sad);
        if (Sadness != null) Sadness.SetActive(activeFace == Sadness);
        if (Angry != null) Angry.SetActive(activeFace == Angry);
    }

    private void HideAllFaces()
    {
        SetFace(null);
    }

    private void RefreshCoeur()
    {
        if (hearts == null) return;

        for (int i = 0; i < hearts.Length; i++)
        {
            if (hearts[i] != null)
                hearts[i].color = i < jauge.Value ? Color.white : heartOff;
        }
    }

    private IEnumerator Defaite()
    {
        isDefeated = true;
        yield return new WaitForSeconds(2f);
        
        SceneFader.Load("LevelSelector");

        jauge.Reset();
        isDefeated = false;
        Refresh();
    }

    public void Boisson(int melange)
    {
        Drink += melange;
    }

    public void Servir()
    {
        ChangeValue(Drink);
        Drink = 0;
    }
}
