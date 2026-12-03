using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class Buttons : MonoBehaviour
{
    public GameObject UIbossText;
    public GameObject UIboss;
    public List<Level> levelsList;

    public void OnPlay()
    {
        SceneManager.LoadScene("LevelSelector");
    }

    public void OnSelectLevel(int levelNum)
    {
        if (levelNum > 0)
        {
            LevelManager.instance.currentLevel = LevelManager.instance.levelsList[levelNum - 1];
            SceneFader.Load("Day" + levelNum.ToString());
        }
    }

    public void OnSelectBOSSRUSH(int levelNum)
    {
        int totalClientsHeureux = LevelManager.instance.GetClientHappyByID(1)
                                + LevelManager.instance.GetClientHappyByID(2)
                                + LevelManager.instance.GetClientHappyByID(3)
                                + LevelManager.instance.GetClientHappyByID(4);

        if (levelNum == 5 && totalClientsHeureux == 12)
        {
            LevelManager.instance.currentLevel = LevelManager.instance.levelsList[levelNum - 1];
            SceneManager.LoadScene("Day" + levelNum.ToString());
        }
        else
        {
            TMP_Text m_TextComponent = UIbossText.GetComponent<TMP_Text>();
            StartCoroutine(BossAffichage());
            m_TextComponent.text = $"La journée spéciale est verrouillée ! Clients heureux actuels : {totalClientsHeureux}/12";
            
            Debug.Log("Boss Rush verrouillé ! Clients heureux actuels : " + totalClientsHeureux + "/12");
        }
    }

    IEnumerator BossAffichage()
    {
        UIboss.SetActive(true);
        yield return new WaitForSeconds(3f);
        UIboss.SetActive(false);
    }

    public void OnHome()
    {
        SceneManager.LoadScene("Menu");
    }

    public void OnExit()
    {
        Application.Quit();
    }
}
