using UnityEngine;
using UnityEngine.UI;
using System.Collections;

[RequireComponent(typeof(Image))]
public class AnimClic : MonoBehaviour
{
    [Header("Paramètres de l'animation")]
    public float duree = 0.35f;
    public float echelleDepart = 0.2f;
    public float echelleFin = 1.8f;

    private Image imageUI;

    void Awake()
    {
        imageUI = GetComponent<Image>();
        imageUI.raycastTarget = false;
    }

    void Start()
    {
        StartCoroutine(AnimerOnde());
    }

    private IEnumerator AnimerOnde()
    {
        float tempsEcoule = 0f;
        Color couleurInitiale = imageUI.color;

        while (tempsEcoule < duree)
        {
            tempsEcoule += Time.unscaledDeltaTime; 
            float progression = tempsEcoule / duree;

            float courbe = 1f - Mathf.Pow(1f - progression, 3f);

            float echelleActuelle = Mathf.Lerp(echelleDepart, echelleFin, courbe);
            transform.localScale = new Vector3(echelleActuelle, echelleActuelle, 1f);

            couleurInitiale.a = Mathf.Lerp(1f, 0f, progression);
            imageUI.color = couleurInitiale;

            yield return null;
        }
        Destroy(gameObject);
    }
}
