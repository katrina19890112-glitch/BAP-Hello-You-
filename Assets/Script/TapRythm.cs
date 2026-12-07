using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;

public class TapRythm : MonoBehaviour
{
    [SerializeField] private Button[] boutons = new Button[4];
    [SerializeField] private GameObject DialogueBox;
    [SerializeField] private GameObject CharacterBox;
    private Color couleurClignotement = Color.green;
    private Color couleurErreur = Color.black;
    private float dureeClignotement = 0.4f;
    private float pauseEntreCouleurs = 0.2f;
    public int nombreMaximumManches = 4;
    public bool TimePause = true;
    private readonly List<int> sequence = new List<int>();
    private AwaitableCompletionSource<int> clicEnAttente;

    [SerializeField] private InkDialogueManager inkManager;  
    private bool success = false;

    private void Start()
    {
        inkManager = FindAnyObjectByType<InkDialogueManager>();
        for (int i = 0; i < boutons.Length; i++)
        {
            int indice = i;
            boutons[indice].onClick.AddListener(
                () => clicEnAttente?.TrySetResult(indice)
            );
        }
        if (TimePause)
        {
        Time.timeScale = 0f;
        }
        _ = GameLoop(destroyCancellationToken);
    }

    private async Awaitable GameLoop(CancellationToken token)
    {
        try
        {
            while (true)
            {
                DialogueBox.SetActive(false);
                CharacterBox.SetActive(false);
                sequence.Clear();
                bool erreur = false;
                while (!erreur && sequence.Count < nombreMaximumManches)
                {
                    sequence.Add(UnityEngine.Random.Range(0, boutons.Length));
                    await Attendre(0.6f, token);
                    foreach (int indice in sequence)
                    {
                        await Clignoter(indice, couleurClignotement, token);
                        await Attendre(pauseEntreCouleurs, token);
                    }
                    foreach (int indiceAttendu in sequence)
                    {
                        int indiceClique = await AttendreClic();
                        if (indiceClique != indiceAttendu)
                        {
                            JaugeManager jaugeManager = FindAnyObjectByType<JaugeManager>();
                            jaugeManager.ChangeValue(-1);
                            await Clignoter(indiceClique, couleurErreur, token);
                            erreur = true;
                            break;
                        }
                        _ = Clignoter(indiceClique, couleurClignotement, token);
                    }
                }
                success = !erreur;
                break;
            }

            Debug.Log(success ? "Gagné !" : "Perdu !");
            Time.timeScale = 1f;
            DialogueBox.SetActive(true);
            CharacterBox.SetActive(true);
            gameObject.SetActive(false);
            inkManager.OnSimonFinished(success);
        }
        catch (OperationCanceledException) { }
    }
    private async Awaitable<int> AttendreClic()
    {
        clicEnAttente = new AwaitableCompletionSource<int>();
        int resultat = await clicEnAttente.Awaitable;
        clicEnAttente = null;
        return resultat;
    }

    private async Awaitable Clignoter(int indice, Color couleur, CancellationToken jeton)
    {
        ChangerCouleur(indice, couleur);
        await Attendre(dureeClignotement, jeton);
        ChangerCouleur(indice, Color.white);
    }

    private static async Awaitable Attendre(float secondes, CancellationToken jeton)
    {
        float tempsFin = Time.unscaledTime + secondes;
        while (Time.unscaledTime < tempsFin)
        {
            await Awaitable.NextFrameAsync(jeton);
        }
    }

    public void ChangerCouleur(int indice, Color couleur)
    {
        Image image = boutons[indice].GetComponent<Image>();
        if (image != null)
            image.color = couleur;
    }

    private void OnDestroy()
    {
        clicEnAttente?.TrySetCanceled();
    }
}
