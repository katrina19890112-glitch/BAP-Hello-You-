
using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneFader : MonoBehaviour
{
    public static SceneFader instance;
    public static bool IsBusy => instance != null && instance.busy;

    CanvasGroup group;
    Text label;
    Image fadeImage;

    bool busy;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Init()
    {
        if (instance != null) return;

        var go = new GameObject("[SceneTransition]");
        DontDestroyOnLoad(go);

        instance = go.AddComponent<SceneFader>();
        instance.Build();
    }

    void Build()
    {
        var canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999;

        gameObject.AddComponent<GraphicRaycaster>();

        group = gameObject.AddComponent<CanvasGroup>();
        group.alpha = 0;
        group.blocksRaycasts = false;

        // Image de transition
        var imgGO = new GameObject("Fade");
        imgGO.transform.SetParent(transform, false);

        fadeImage = imgGO.AddComponent<Image>();
        fadeImage.color = Color.black;
        fadeImage.raycastTarget = false;

        var rt = fadeImage.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        // Texte blanc
        var txtGO = new GameObject("Label");
        txtGO.transform.SetParent(transform, false);

        label = txtGO.AddComponent<Text>();
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.fontStyle = FontStyle.Bold;
        label.fontSize = 72;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = Color.white;
        label.raycastTarget = false;

        var trt = label.rectTransform;
        trt.anchorMin = Vector2.zero;
        trt.anchorMax = Vector2.one;
        trt.offsetMin = Vector2.zero;
        trt.offsetMax = Vector2.zero;
    }

    public static void Load(
        string sceneName,
        string text = "",
        float fadeOut = 0.2f,
        float fadeIn = 0.6f)
    {
        if (instance == null || instance.busy) return;

        instance.StartCoroutine(
            instance.Routine(sceneName, text, fadeOut, fadeIn)
        );
    }

    public static void Light(
        float fadeOut = 0.2f,
        float fadeIn = 0.6f)
    {
        if (instance == null || instance.busy) return;

        instance.StartCoroutine(
            instance.RoutineLight(fadeOut, fadeIn)
        );
    }

    IEnumerator Routine(
        string sceneName,
        string text,
        float fadeOut,
        float fadeIn)
    {
        busy = true;
        group.blocksRaycasts = true;

        fadeImage.color = Color.black;
        label.color = Color.white;
        label.text = text;

        yield return Fade(0, 1, fadeOut);

        var op = SceneManager.LoadSceneAsync(sceneName);

        while (!op.isDone)
            yield return null;

        yield return null;
        yield return null;

        yield return Fade(1, 0, fadeIn);

        label.text = "";
        group.blocksRaycasts = false;
        busy = false;
    }

    IEnumerator RoutineLight(float fadeOut, float fadeIn)
    {
        busy = true;
        group.blocksRaycasts = true;

        fadeImage.color = Color.white;
        label.text = "";

        yield return Fade(0, 1, fadeOut);

        yield return null;
        yield return null;

        yield return Fade(1, 0, fadeIn);

        group.blocksRaycasts = false;
        busy = false;
    }

    IEnumerator Fade(float from, float to, float duration)
    {
        if (duration <= 0)
        {
            group.alpha = to;
            yield break;
        }

        float t = 0;

        while (t < duration)
        {
            t += Time.unscaledDeltaTime;

            group.alpha = Mathf.Lerp(from, to, t / duration);

            yield return null;
        }

        group.alpha = to;
    }
}
