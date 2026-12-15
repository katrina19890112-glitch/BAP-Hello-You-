using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Ink.Runtime;
using UnityEngine.UI;
using TMPro;
using Path = System.IO.Path;
using System.IO;
using UnityEngine.Video;
using System.Threading;
using UnityEngine.Rendering;
using Unity.VisualScripting;


public class InkDialogueManager : MonoBehaviour
{
    public static event Action<Story> OnCreateStory;

    private const string PlayerName = "VOUS";

    //Ink file assest
    [SerializeField]
    [Header("InkJson File")]
    private TextAsset inkJSONAsset = null;
    // The story class generated from the json file
    public Story story;
    [SerializeField]
    public List<AllExpressions> allExpressions;
    //The canvas that display all the story text
    private Transform canvas = null;
    //Children of the ui component
    private Transform dialogueBox;
    private Transform dialogueBoxText;
    private Transform characterNameBox;
    private Transform characterNameText;
    private Transform choiceBox;
    private Transform choiceButton;
    private Transform characterBox;
    private Transform LogBox;
    private Transform LogText;
    private Transform cvPanel;
    private Transform jaugePanel;
    private Transform pausePanel;
    private Transform canContinueIcon;
    private List<Transform> characterImages = new List<Transform>();
    private List<string> charactersPos = new List<string>();
    [SerializeField]
    private float typingSpeed = 0.04f;
    private int[] motionStyles = { 0 };
    private float motionSpeed = 1f;
    private float motionPhaseStep = 0.25f;

    private string savePath;
    private const string SaveFileName = "01.json";
    private bool hideJauge = false;

    private ChoiceScatter scatter;
    private bool characterShown = false;
    bool storyEnded;

    [Header("Animations")]
    public Animator animCharacter;

    [Serializable]
    public class AllExpressions
    {
        //character Name
        public string characterName;
        public Expression[] expressions;
    }

    [Serializable]
    public class Expression
    {
        //expression
        public string expression;
        //sprite
        public Sprite img;
    }

    [Header("Timer")]
    public GameObject timerPrefab;

    [Header("Pictures")]
    [SerializeField] private Image Verre;
    [SerializeField] private List<PictureEntry> pictures = new List<PictureEntry>();

    [Serializable]
    public class PictureEntry
    {
        public int id;         
        public Image pictureDisplay;  
    }

    [Header("SFX")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip explosionClip;
    [SerializeField] private AudioClip[] sfxClips;

    [Header("VFX (Video)")]
    [SerializeField] private VideoPlayer explosionVideo;
    [SerializeField] private RawImage explosionRawImage;
    [SerializeField] private float explosionDelay = 0.5f;
    [SerializeField] private string explosionFileName = "explosion.mp4";
    [Header("Simon")]
    public GameObject Tap;
    private bool simonRunning = false;

    [Header("Timer Progress Bar")]
    public TimerProgressBar Timer;
    public GameObject Bar;

    [Header("Jauge")]
    public GameObject JaugeUI;
    private bool canContinueToNextLine = true;
    private string currentLineText = "";
    //token call the stop of awaitable animation of texttyping
    private CancellationTokenSource typingCts;

    [Header("Secousse UI")]
    [SerializeField] private RectTransform CharacterRect;
    [SerializeField] private float shakeMagnitude = 15f;

    [Header("Rotation des choix")]
    [SerializeField] private float rayonRotation = 250f;
    private float angleRotation = 0f;
    private bool rotationActive = false;
    private bool RayonPair = false;
    private float vitesseRotation = 45f; 
    [SerializeField] private float xD = -550;
    [SerializeField] private float yD = 200;
    
    private Coroutine shakeRoutine;
    // Timer invisible du tuto (voir launchTuto)
    private Coroutine tutoRoutine;
    private Vector2 originalAnchoredPos;
    private bool pendingLose = false;

    [Header("TV SHOW !!!")]

    [SerializeField] private GameObject Rideaux;

    [Header("Pero Parle Pas")]
    [SerializeField] private Image clientImage;   
    [SerializeField] private float dimScale = 0.95f;
    [SerializeField] private float dimOffsetY = -20f;
    [SerializeField] private Color dimColor = new Color(0.55f, 0.55f, 0.55f, 1f); 
    private bool dimmed;

    void Awake()
    {
        savePath = Path.Combine(Application.persistentDataPath, SaveFileName);
        //Find the components
        canvas = transform.Find("UI Canvas");
        dialogueBox = canvas.Find("Dialogue Box");
        dialogueBoxText = dialogueBox.Find("Text");
        characterNameBox = dialogueBox.Find("Character Name Box");
        characterNameText = characterNameBox.Find("Text");
        choiceBox = canvas.Find("Choice Box");
        scatter = choiceBox.GetComponent<ChoiceScatter>();
        choiceButton = choiceBox.Find("Choice Button");
        characterBox = canvas.Find("Character Box");
        LogBox = canvas.Find("Log Box");
        LogText = LogBox.Find("Viewport/Content/Text");
        cvPanel = canvas.Find("CV Panel");
        jaugePanel = canvas.Find("Jauge");
        pausePanel = canvas.Find("Pause");
        canContinueIcon = dialogueBox.Find("ContinueIcon");

        Rideaux.SetActive(false);

        for (int i = 0; i < characterBox.childCount; i++)
        {
            characterImages.Add(characterBox.GetChild(i));
            charactersPos.Add("");
        }

        if (explosionVideo != null)
        {
            explosionRawImage.enabled = false;
            SetupExplosionSource();
            explosionVideo.Prepare();
            explosionVideo.loopPointReached += OnExplosionVideoEnd;
        }



        // Quand le timer CV se termine, on passe à la suite du dialogue
        if (Timer != null)
        {
            Timer.OnTimerEnd += OnCVTimerEnd;
        }
        else
        {
            Debug.LogError("Timer (TimerProgressBar) non assigné dans l'Inspector !");
        }

        if(CharacterRect == null)
            CharacterRect = GetComponent<RectTransform>();

        if (CharacterRect != null)
            originalAnchoredPos = CharacterRect.anchoredPosition;
    }

    void Start()
    {
        StartStory();
    }

    void Update()
    {
        if (!rotationActive || !choiceBox.gameObject.activeSelf || CharacterRect == null) return;
        
        angleRotation += vitesseRotation * Time.deltaTime;

        Vector3 centreMonde = CharacterRect.TransformPoint(CharacterRect.rect.center);

        int total = story.currentChoices.Count;
        for (int i = 0; i < total; i++)
        {
            RectTransform rt = choiceBox.GetChild(i) as RectTransform;
            if (rt == null || !rt.gameObject.activeSelf) continue;

            float sens = (i % 2 == 0) ? -1f : 1f;
            float TimeRota = angleRotation * ((3f * i)+ 5f );
            if(RayonPair!)
            {
                TimeRota = angleRotation * ((3f * i)+ 5f );
            }
            else
            {
                TimeRota = angleRotation * 5f;
            }
            float angle = (i * (360f / total) + sens * (TimeRota)) * Mathf.Deg2Rad;
            float Rayon = (i % 2 == 0) ? 150f : 400f;
            if(RayonPair!)
            {
                Rayon = (i+1)*150f;
            }
            else
            {
                Rayon = (i % 2 == 0) ? 150f : 400f;
            }

            Vector3 offset = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * Rayon;
            Vector3 decalage = new Vector3(xD, yD);
            rt.localPosition = centreMonde + offset + decalage;
        }
    }

    // Creates a new Story object with the compiled story which we can then play!
    void StartStory()
    {
        story = new Story(inkJSONAsset.text);

        // Toujours disponibles
        story.BindExternalFunction("Consequence",() => Consequence());
        story.BindExternalFunction<int>("CVImage", ChangeImage);
        story.BindExternalFunction<int>("Tuto", Tuto);
        story.BindExternalFunction("CVImageStop",() => HideAllPictures());
        story.BindExternalFunction<int>("ServiceAnim", AnimService);
        story.BindExternalFunction<int>("AnimPerso", AnimPerso);
        story.BindExternalFunction<int>("Timide", Timide);
        story.BindExternalFunction<int>("TimerStart", ShowTimerObject);
        story.BindExternalFunction("TimerStop",() => DeleteTimerObject());
        story.BindExternalFunction("PlayExplosion", () => PlayExplosion());
        story.BindExternalFunction("Post", () => PostLevelTime());
        story.BindExternalFunction("PostFinish", () => PostFinish());
        story.BindExternalFunction("Light", () => LightTransfo());
        story.BindExternalFunction<int>("TimerCV", launch);
        story.BindExternalFunction<int>("TimerTuto", launchTuto);
        story.BindExternalFunction<int, Choice>("TimerQuestion", launchQuestion);
        story.BindExternalFunction<int>("SFXManager", SFXManager);
        story.BindExternalFunction<string, float, float>("ChoiceMotion", (styles, speed, phase) =>
        {
            string[] parts = styles.Split(',');
            motionStyles = new int[parts.Length];
            for (int i = 0; i < parts.Length; i++) int.TryParse(parts[i].Trim(), out motionStyles[i]);
            motionSpeed = speed;
            motionPhaseStep = phase;
        });
        story.BindExternalFunction("ScatterChoices", () => scatter.Request());
        story.BindExternalFunction("Simon",() => Simon());
        story.BindExternalFunction<bool, bool, float>("SetChoiceRotation", (actif, Pair, vitesse) =>
        {
            RayonPair = Pair;
            rotationActive = actif;
            vitesseRotation = vitesse;
            if (!actif) angleRotation = 0f;
        });
        story.BindExternalFunction("TV",() => TV());

        JaugeManager jaugeManager = FindAnyObjectByType<JaugeManager>();
        JaugeManagerDouble jaugeManager2 = FindAnyObjectByType<JaugeManagerDouble>();
        LevelManager levelManager = FindAnyObjectByType<LevelManager>();
        Coloriage coloriage = FindAnyObjectByType<Coloriage>();
        if (jaugeManager != null)
        {
            story.BindExternalFunction<int>("ChangeValue", jaugeManager.ChangeValue);
            story.BindExternalFunction<int>("SetComfortThisPNJ", jaugeManager.InitialiseComfort);
            story.BindExternalFunction<int>("SetJaugeMode", jaugeManager.SetMode);

            story.BindExternalFunction<int>("Boisson", jaugeManager.Boisson);
            story.BindExternalFunction("ServirBoisson", () => jaugeManager.Servir());

            story.BindExternalFunction("DivideJauge", () => jaugeManager.DivideJauge());
            story.BindExternalFunction("MergeJauge", () => jaugeManager.MergeJauge());
        }
        else
        {
            Debug.LogError("JaugeManager not found in the scene!");
        }
        if (jaugeManager2 != null)
        {
            story.BindExternalFunction<int>("ChangeValue2", jaugeManager2.ChangeValueDouble);
            story.BindExternalFunction<int>("SetComfortThisPNJ2", jaugeManager2.InialiseComfortDouble);
        }
        else
        {
            Debug.LogError("JaugeManager2 not found in the scene!");
        }
        if (levelManager != null)
        {
            story.BindExternalFunction("HappyPlus", levelManager.ClientHappy);
        }
        else
        {
            Debug.LogError("LevelManager not found in the scene!");
        }
        if (coloriage != null)
        {
            story.BindExternalFunction<string, int, int, int>("colorier", coloriage.Colorier);
        }
        else
        {
            Debug.LogError("Coloriage not found in the scene!");
        }

        if (OnCreateStory != null) OnCreateStory(story);
        ContinueStory();
    }

    private void SetDim(bool on)
    {
        if (clientImage == null || on == dimmed) return;
        dimmed = on;
        RectTransform rt = clientImage.rectTransform;
        rt.localScale *= on ? dimScale : 1f / dimScale;
        rt.anchoredPosition += new Vector2(0f, on ? dimOffsetY : -dimOffsetY);
        clientImage.color = on ? dimColor : Color.white;
    }

    public void DeleteTimerObject()
    {
        timerPrefab.SetActive(true);
    }

    public void ShowTimerObject(int time)
    {
        timerPrefab.SetActive(true);

        Timer timer = timerPrefab.GetComponent<Timer>();
        if (timer != null)
            timer.ActivateTimer(time);
    }
    public void Consequence()
    {
        SceneFader.Load("StartGame");
    }

    // Appelée depuis Ink : ~ TimerCV(10)
    public void launch(int time)
    {
        if (time <= 0)
        {
            Timer.Stop();
            Bar.SetActive(false);
            return;
        }
        
        Bar.SetActive(true);
        Timer.StartTimer(time, true);
    }

    // Appelée depuis Ink : ~ TimerTuto(5)
    // Timer invisible : pas de barre, pas de perte de jauge,
    // il fait juste continuer l'histoire à la fin du délai.
    public void launchTuto(int time)
    {
        CancelTutoTimer();

        if (time <= 0) return;

        tutoRoutine = StartCoroutine(TutoTimerCoroutine(time));
    }

    private IEnumerator TutoTimerCoroutine(float time)
    {
        yield return new WaitForSeconds(time);
        tutoRoutine = null;
        ContinueStory();
    }

    private void CancelTutoTimer()
    {
        if (tutoRoutine != null)
        {
            StopCoroutine(tutoRoutine);
            tutoRoutine = null;
        }
    }

    public void launchQuestion(int time, Choice choice)
    {
        if (time <= 0)
        { 
            Timer.Stop();
            OnClickChoiceButton(choice);
            return;
        }

        Bar.SetActive(true);
        Timer.StartTimer(time, true);
    }

    // Appelée automatiquement quand le timer arrive à 0
    private void OnCVTimerEnd()
    {
        Bar.SetActive(false);
        choiceBox.gameObject.SetActive(false);
        JaugeManager jaugeManager = FindAnyObjectByType<JaugeManager>();
        jaugeManager.ChangeValue(-1);
        ContinueStory();
    }

    public void ChangeImage(int number)
    {
        foreach (PictureEntry entry in pictures)
        {
            if (entry.pictureDisplay != null)
                entry.pictureDisplay.gameObject.SetActive(false);
        }

        if (number <= 0) return;

        foreach (PictureEntry entry in pictures)
        {
            if (entry.id == number && entry.pictureDisplay != null)
            {
                entry.pictureDisplay.gameObject.SetActive(true);
                return;
            }
        }

        Debug.LogWarning("ChangeImage : aucune image avec l'id " + number);
    }

    public void HideAllPictures()
    {
        foreach (PictureEntry entry in pictures)
        {
            if (entry.pictureDisplay != null)
                entry.pictureDisplay.gameObject.SetActive(false);
        }
    }

    public void AnimService(int number)
    {
        if (number == 0)
        {
            Verre.gameObject.SetActive(false);
            return;
        }

        else if (number == 1)
        {
            Verre.gameObject.SetActive(true);
            return;
        }


        Debug.LogWarning("ChangeImage : aucune image avec l'id " + number);
    }

    public void Simon()
    {
        simonRunning = true;
        Tap.SetActive(true);
    }

    public void OnSimonFinished(bool success)
    {
        story.variablesState["simonSuccess"] = success;
        simonRunning = false;
        ContinueStory();           
    }

    public void AnimPerso(int number)
    {
        if (number == 1) characterShown = true;
        else if (number == 2 || number == 3) characterShown = false;
        StartCoroutine(AnimPersoDelayed(number));
    }

    public void Tuto(int number)
    {
        if(number == 1) 
        {
            jaugePanel.gameObject.SetActive(false);
            hideJauge = true;
            JaugeUI.SetActive(false);
        }
        else if(number == 0) 
        {
            jaugePanel.gameObject.SetActive(true);
            hideJauge = false;
            JaugeUI.SetActive(true);
        }
    }

    private IEnumerator AnimPersoDelayed(int number)
    {
        yield return null;

        if (!animCharacter.gameObject.activeInHierarchy) yield break;

        if (number == 1) animCharacter.SetTrigger("Arrive");
        else if (number == 2) animCharacter.SetTrigger("Part");
        else if (number == 3) animCharacter.SetTrigger("PartLose");
        else if (number == 4) animCharacter.SetTrigger("fadeVS");
    }

    private void ResetCharacterAnim()
    {
        if (animCharacter == null || !animCharacter.gameObject.activeInHierarchy) return;

        animCharacter.ResetTrigger("Arrive");
        animCharacter.ResetTrigger("Part");
        animCharacter.ResetTrigger("PartLose");
        animCharacter.ResetTrigger("fadeVS");

        animCharacter.Play(characterShown ? "Idle" : "CharaHidden", 0, 0f);
        animCharacter.Update(0f);
    }

    public void Timide(int number)
    {
        TMP_Text tmp = dialogueBoxText.GetComponent<TMP_Text>();
        if (number == 0)
        {
            tmp.fontSizeMax = 72;
        }
        else if (number == 1)
        {
            tmp.fontSizeMax = 54;
        }
    }

    public void TriggerShake(float magnitude)
    {
        if (CharacterRect == null) return;

        if (shakeRoutine != null)
            StopCoroutine(shakeRoutine);
        Debug.Log("Shake");

        shakeRoutine = StartCoroutine(ShakeCoroutine(magnitude));
    }

    private IEnumerator ShakeCoroutine(float magnitude)
    {
        float x = originalAnchoredPos.x;
        float y = 1f * magnitude;
        CharacterRect.anchoredPosition = originalAnchoredPos + new Vector2(x, y);
        yield return new WaitForSeconds(0.1f);
        CharacterRect.anchoredPosition = originalAnchoredPos;
        shakeRoutine = null;
    }

    public void PostLevelTime()
    {
        JaugeUI.SetActive(false);
        cvPanel.gameObject.SetActive(false);
        dialogueBox.gameObject.SetActive(true);
        jaugePanel.gameObject.SetActive(false);
        pausePanel.gameObject.SetActive(true);
        characterBox.gameObject.SetActive(true);
    }

    public void PostFinish()
    {
        //SceneFader.Load("LevelSelector");
    }

    public void SFXManager(int numberSFX)
    {
        int index = numberSFX - 1;
    
        if (sfxSource != null && index >= 0 && index < sfxClips.Length && sfxClips[index] != null)
        {
            sfxSource.PlayOneShot(sfxClips[index]);
        }
    }

    public void LoseAction()
    {
        pendingLose = true;
    }

    public void TV()
    {
        Rideaux.SetActive(true);
    }
    public void ContinueStory()
    {
        if (simonRunning) return;

        ResetCharacterAnim();

        // Le saut se fait ici, quand Ink n'exécute plus rien
        if (pendingLose)
        {
            pendingLose = false;
            story.ChoosePathString("LOSE");
        }

        if (story.canContinue)
        {
            TriggerShake(shakeMagnitude);
            dialogueBox.gameObject.SetActive(true);
            choiceBox.gameObject.SetActive(false);

            string text = story.Continue().Trim();
            List<string> tags = story.currentTags;

            // Si la perte a été déclenchée PENDANT ce Continue()
            // (ex : ~ChangeValue(-1) sur la ligne qui vient d'être lue),
            // on affiche d'abord la ligne actuelle, le saut aura lieu au clic suivant.
            PrintContent(text, tags);
        }
        else if (story.currentChoices.Count > 0)
        {
            choiceBox.gameObject.SetActive(true);
            dialogueBox.gameObject.SetActive(false);
            if (story.currentChoices.Count > choiceBox.childCount)
            {
                Transform newButton = Instantiate(choiceButton, choiceBox);
            }

            int[] order = ShuffledOrder(story.currentChoices.Count);

            for (int i = 0; i < choiceBox.childCount; i++)
            {
                if (i < story.currentChoices.Count)
                {
                    Choice choice = story.currentChoices[order[i]];
                    Transform slot = choiceBox.GetChild(i);
                    slot.gameObject.SetActive(true);
                    Button btn = slot.GetComponentInChildren<Button>(true);
                    btn.onClick.RemoveAllListeners();
                    btn.onClick.AddListener(delegate { OnClickChoiceButton(choice); });
                    slot.GetComponentInChildren<TMP_Text>(true).text = choice.text.Trim();
                    PlayChoiceMotion(btn.GetComponent<Animator>(), i);
                }
                else
                {
                    choiceBox.GetChild(i).gameObject.SetActive(false);
                }
            }
            scatter.Apply(story.currentChoices.Count);
            SetDim(characterShown);
        }
        else
        {
            if (storyEnded) return;
            storyEnded = true;
            Debug.Log("story ends");
            if (LevelManager.instance != null)
            {
                LevelManager.instance.ReachStar();
            }
            else
            {
                Debug.LogError("LevelManager permanent introuvable dans la scène !");
            }
        }
    }

    //calcule and return an order for the choices
    private int[] ShuffledOrder(int count)
    {
        int[] order = new int[count];
        for (int i = 0; i < count; i++) order[i] = i;

        for (int i = count - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            (order[i], order[j]) = (order[j], order[i]);
        }
        return order;
    }

    public void LightTransfo()
    {
        SceneFader.Light();
    }

    public void PrintContent(string content, List<string> tags)
    {
        /*Important rules
        * 1. #CHAR:A:Happy 
        * character A sprite happy
        * Show Character A happy image
        * 2. #POS:0
        * 0-left,1-centre,2-right
        * 3. #CV:
        * affiche le panneau CV (la ligne ne doit PAS avoir de tag CHAR)
        */

        currentLineText = content;

        // 1) Ligne CV ? -> on affiche le panneau CV et on s'arrête là
        bool isCV = false;
        foreach (string t in tags)
        {
            if (t.Trim().StartsWith("CV")) { isCV = true; break; }
        }

        if (isCV)
        {
            hideJauge = false;
            JaugeUI.SetActive(false);
            cvPanel.gameObject.SetActive(true);
            dialogueBox.gameObject.SetActive(false);
            jaugePanel.gameObject.SetActive(false);
            pausePanel.gameObject.SetActive(true);
            characterBox.gameObject.SetActive(false);

            cvPanel.Find("Text").GetComponent<TMP_Text>().text = content;
            return;
        }

        // 2) Sortie du mode CV (une seule fois par ligne)
        CancelTutoTimer();
        if (Timer != null) Timer.Stop();
        if (Bar != null) Bar.SetActive(false);
        HideAllPictures(); // remplace ~CVImageStop() côté Ink

        JaugeUI.SetActive(true);
        cvPanel.gameObject.SetActive(false);
        dialogueBox.gameObject.SetActive(true);
        jaugePanel.gameObject.SetActive(!hideJauge);
        pausePanel.gameObject.SetActive(true);
        characterBox.gameObject.SetActive(true);

        string[] tagSplit;
        Sprite characterImage = null;
        string characterName = "";
        int characterPos = 1;
        bool explode = false;

        // 3) Lecture des tags
        for (int i = 0; i < tags.Count; i++)
        {
            if (!tags[i].Contains(":")) continue;

            tagSplit = tags[i].Trim().Split(":");

            if (tagSplit[0] == "FX")
            {
                if (tagSplit[1] == "Explosion") explode = true;
                else if (tagSplit[1] == "ShowJauge") hideJauge = false;
            }
            else if (tagSplit[0] == "CHAR")
            {
                characterName = tagSplit[1];
                string expression = tagSplit.Length > 2 ? tagSplit[2] : "";
                for (int j = 0; j < allExpressions.Count; j++)
                {
                    if (allExpressions[j].characterName != characterName) continue;

                    for (int k = 0; k < allExpressions[j].expressions.Length; k++)
                    {
                        if (allExpressions[j].expressions[k].expression == expression)
                        {
                            characterImage = allExpressions[j].expressions[k].img;
                        }
                    }
                }
            }
            else if (tagSplit[0] == "POS")
            {
                characterPos = Int32.Parse(tagSplit[1]);
            }
            else if (tagSplit[0] == "OVERTALK")
            {
                EnterOvertTalk();
            }
            else if (tagSplit[0] == "ENDOVERTALK")
            {
                ExitOverTalk();
            }
        }

        // 4) Affichage (une seule fois)
        if (characterImage != null)
        {
            if (charactersPos.Contains(characterName))
            {
                characterImages[charactersPos.IndexOf(characterName)].gameObject.SetActive(false);
                charactersPos[charactersPos.IndexOf(characterName)] = "";
            }
            characterImages[characterPos].gameObject.SetActive(true);
            characterImages[characterPos].GetComponent<Image>().sprite = characterImage;
            charactersPos[characterPos] = characterName;
        }

        if (characterName != "")
        {
            characterNameBox.gameObject.SetActive(true);
            characterNameText.GetComponent<TMP_Text>().text = characterName;
            characterNameBox.GetComponent<RectTransform>().anchoredPosition =
                new Vector2(characterName == PlayerName ? 265f : -665f, 100f);
        }
        else
        {
            characterNameBox.gameObject.SetActive(false);
        }

        SetDim(characterName == PlayerName && characterShown && !simonRunning);

        StartTyping(content);

        LogText.GetComponent<TMP_Text>().text +=
            "<color=red>" + characterName + "</color>    " + content + " <br>";

        if (explode)
        {
            hideJauge = true;
            jaugePanel.gameObject.SetActive(false);
            PlayExplosion();
        }
    }

    //display text with typing effect animation
    private async Awaitable DisplayLineAsync(string line, CancellationToken token)
    {
        TMP_Text tmp = dialogueBoxText.GetComponent<TMP_Text>();
        tmp.text = "";
        canContinueToNextLine = false;
        canContinueIcon.gameObject.SetActive(false);
        try
        {
            foreach (char letter in line.ToCharArray())
            {
                tmp.text += letter;
                await Awaitable.WaitForSecondsAsync(typingSpeed, token);
            }
        }
        catch (OperationCanceledException)
        {
            return;
        }
        canContinueToNextLine = true;
        canContinueIcon.gameObject.SetActive(true);
    }

    private void StartTyping(string line)
    {
        CancelTyping();
        typingCts = new CancellationTokenSource();
        _ = DisplayLineAsync(line, typingCts.Token);
    }

    private void CancelTyping()
    {
        if (typingCts == null) return;
        typingCts.Cancel();
        typingCts.Dispose();
        typingCts = null;
    }

    private void PlayChoiceMotion(Animator anim, int index)
    {
        int style = motionStyles[Mathf.Min(index, motionStyles.Length - 1)];
        anim.speed = motionSpeed;
        anim.Play("Motion" + style, 0, (index * motionPhaseStep) % 1f);
    }

    // after press choice
    void OnClickChoiceButton(Choice choice)
    {
        story.ChooseChoiceIndex(choice.index);
        choiceBox.gameObject.SetActive(false);
        ContinueStory();
    }

    public void OnClickDialogueArea()
    {
        // if there is a choice currently displayed, do not process dialogue area click
        if (choiceBox.gameObject.activeSelf) return;

        if (!canContinueToNextLine)
        {
            // first click: triggered while typing
            // action: stop the typing, instantly display the entire sentence, and change the state to "completed"
            CancelTyping();
            dialogueBoxText.GetComponent<TMP_Text>().text = currentLineText;
            canContinueToNextLine = true;
            canContinueIcon.gameObject.SetActive(true);
        }
        else
        {
            // second click: typing has finished (whether naturally or completed by the first click)
            // action: safely proceed to the next line
            ContinueStory();
        }
    }

    public void PlayExplosion()
    {
        StartCoroutine(PlayExplosionDelayed(explosionDelay));
    }
    private void SetupExplosionSource()
    {
    #if UNITY_WEBGL && !UNITY_EDITOR
    explosionVideo.clip = null;
    explosionVideo.source = VideoSource.Url;
    explosionVideo.url = Path.Combine(Application.streamingAssetsPath, explosionFileName);
    #endif

    }

    private IEnumerator PlayExplosionDelayed(float delay)
    {
        yield return new WaitForSeconds(delay);

        if (sfxSource != null && explosionClip != null)
            sfxSource.PlayOneShot(explosionClip);

        if (explosionVideo != null)
        {
            if (!explosionVideo.isPrepared)
            {
                explosionVideo.Prepare();
                while (!explosionVideo.isPrepared) yield return null;
            }
            explosionVideo.time = 0;
            explosionVideo.Play();
            while (!explosionVideo.isPlaying) yield return null;
            explosionRawImage.enabled = true;
        }
    }

    private void OnExplosionVideoEnd(VideoPlayer vp)
    {
        explosionRawImage.enabled = false;
        vp.Prepare();
    }

    void OnDestroy()
    {
        CancelTyping();
        CancelTutoTimer();
        if (explosionVideo != null)
            explosionVideo.loopPointReached -= OnExplosionVideoEnd;
        if (Timer != null)
            Timer.OnTimerEnd -= OnCVTimerEnd;
    }

    void EnterOvertTalk()
    {
        //get dialogue component and its child which contains text field(text meshpro)
        TMP_Text overtalkText = dialogueBoxText.GetComponent<TMP_Text>();
        //autosize diabled
        overtalkText.enableAutoSizing = false;
        overtalkText.fontSize = 72;
    }

    void ExitOverTalk()
    {
        TMP_Text overtalkText = dialogueBoxText.GetComponent<TMP_Text>();
        overtalkText.enableAutoSizing = true;
    }


    #region  SL
    public string SaveInk()
    {
        string savedJson = story.state.ToJson();
        return savedJson;
    }

    public void LoadInk(string savedJson)
    {
        story.state.LoadJson(savedJson);
    }

    public void OnSave()
    {
        try
        {
            string json = SaveInk();
            File.WriteAllText(savePath, json);
            Debug.Log("Saved to: " + savePath);
        }
        catch (Exception e)
        {
            Debug.LogError("Save failed: " + e.Message);
        }
    }

    public void OnLoad()
    {
        if (!File.Exists(savePath))
        {
            Debug.LogWarning("No save file found at: " + savePath);
            return;
        }

        try
        {
            for (int i = 0; i < charactersPos.Count; i++)
            {
                charactersPos[i] = "";
                characterImages[i].gameObject.SetActive(false);
            }
            LogText.GetComponent<TMP_Text>().text = "";

            string json = File.ReadAllText(savePath);
            LoadInk(json);
            ContinueStory();
        }
        catch (Exception e)
        {
            Debug.LogError("Load failed: " + e.Message);
        }
    }

    public void OnLog()
    {
        LogBox.gameObject.SetActive(true);
    }
    #endregion

    #region RPG
    public void OnCheck()
    {

    }

    public void SetCurrentIndex(string ChoiceText)
    {
        bool isFind = false;
        for (int i = 0; i < story.currentChoices.Count; i++)
        {
            if (story.currentChoices[i].text == ChoiceText)
            {
                if (isFind)
                {
                    Debug.Log("BUG: Can't have duplicate choices : " + ChoiceText);
                    break;
                }
                story.ChooseChoiceIndex(story.currentChoices[i].index);
                isFind = true;
            }
        }

        if (!isFind)
        {
            Debug.Log("Warning: Choice does not exist : " + ChoiceText);
        }
        else
        {
            ContinueStory();
        }
    }
    #endregion

}