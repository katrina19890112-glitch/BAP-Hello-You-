using UnityEngine;
using UnityEngine.InputSystem;

public class ClicManager : MonoBehaviour
{
    public static ClicManager Instance { get; private set; }

    [Header("Configuration UI")]
    public RectTransform conteneurCanvas;
    public GameObject prefabEffetUI;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);
    }

    void Update()
    {
        if (Pointer.current != null && Pointer.current.press.wasPressedThisFrame)
        {
            Vector2 positionEcran = Pointer.current.position.ReadValue();
            AfficherEffetUI(positionEcran);
        }
    }

    private void AfficherEffetUI(Vector2 positionEcran)
    {
        if (prefabEffetUI == null || conteneurCanvas == null) return;

        GameObject effet = Instantiate(prefabEffetUI, conteneurCanvas);
        effet.transform.position = positionEcran;
    }
}
