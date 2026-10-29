using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class JaugeManager : MonoBehaviour
{
    public Image uiImage;
    public GameObject smile;
    public GameObject simp;
    public GameObject bad;
    public GameObject lose;

    int jauge = 0;
    bool defaite = false;

    void Start()
    {
        lose.SetActive(false);
    }

    void Update()
    {
        if (jauge == 2)
        {
            uiImage.color = new Color(0f, 1f, 0f, 1f);
        }    
        else if (jauge == 1)
        {
            uiImage.color = new Color(0f, 0.5f, 0f, 1f);
            bad.SetActive(false);
            simp.SetActive(false);
            smile.SetActive(true);
        }
        else if (jauge == 0)
        {
            uiImage.color = new Color(1f, 1f, 0f, 1f);
            bad.SetActive(false);
            simp.SetActive(true);
            smile.SetActive(false);
        }
        else if (jauge == -1)
        {
            uiImage.color = new Color(1f, 0.5f, 0f, 1f);
            bad.SetActive(true);
            simp.SetActive(false);
            smile.SetActive(false);
        }
        else if (jauge == -2)
        {
            uiImage.color = new Color(1f, 0f, 0f, 1f);
        }
        else if (jauge <= -3 && !defaite)
        {
            StartCoroutine(Defaite());
        }
    }

    public void BonneRep()
    {
        jauge += 1;
        if(jauge > 2)
        {
            jauge -= 1;
        }
    }

    public void MauvaiseRep()
    {
        jauge -= 1;
    }

    IEnumerator Defaite()
    {
        defaite = true;
        lose.SetActive(true);

        yield return new WaitForSeconds(2f);

        jauge = 0;
        lose.SetActive(false);
        defaite = false;
    }
}
