using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Coloriage : MonoBehaviour
{
    [System.Serializable]
    public class Partie
    {
        public string PartieName;
        public Image PartieCorps;
        public ParticleSystem Particules; 
    }

    [SerializeField] private List<Partie> Parties;
    private Dictionary<string, Partie> dictionnaireParties = new Dictionary<string, Partie>();

    void Awake()
    {
        foreach (var p in Parties)
        {
            dictionnaireParties[p.PartieName] = p;
        }
    }

    public void Colorier(string nomPartie, int R, int G, int B)
    {
        if (dictionnaireParties.TryGetValue(nomPartie, out Partie partie))
        {
            Color32 nouvelleCouleur = new Color32((byte)R, (byte)G, (byte)B, 255);

            if (partie.PartieCorps != null)
            {
                partie.PartieCorps.color = nouvelleCouleur;
            }

            if (partie.Particules != null)
            {
                partie.Particules.gameObject.SetActive(true);
                
                var main = partie.Particules.main;
                main.startColor = new ParticleSystem.MinMaxGradient(nouvelleCouleur);
                
                partie.Particules.Play();
            }
        }
        else
        {
            Debug.LogWarning($"Partie introuvable : {nomPartie}");
        }
    }

    public void LeftBleu() => Colorier("Left", 0, 0, 255);
    public void LeftVert() => Colorier("Left", 0, 255, 0);
    public void LeftRouge() => Colorier("Left", 255, 0, 0);

    public void UpBleu() => Colorier("Up", 0, 0, 255);
    public void UpVert() => Colorier("Up", 0, 255, 0);
    public void UpRouge() => Colorier("Up", 255, 0, 0);

    public void RightBleu() => Colorier("Right", 0, 0, 255);
    public void RightVert() => Colorier("Right", 0, 255, 0);
    public void RightRouge() => Colorier("Right", 255, 0, 0);
}
