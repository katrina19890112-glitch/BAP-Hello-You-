using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LevelCards : MonoBehaviour
{
    public List<GameObject> cards = new List<GameObject>();

    private void Start()
    {
        foreach (Transform child in transform)
        {
            cards.Add(child.gameObject);
        }
        CheckLevel();
    }

    private void CheckLevel()
    {
        if (levelManager.instance == null)
        {
            Debug.LogError("LevelManager.instance est manquant dans la scène !");
            return;
        }

        for (int i = 0; i < cards.Count; i++)
        {
            if (i >= levelManager.instance.levelsList.Count) break;

            var currentLevel = levelManager.instance.levelsList[i];

            if (currentLevel.isUnlocked)
            {
                if (cards[i].TryGetComponent<CanvasGroup>(out CanvasGroup canvasGroup))
                {
                    canvasGroup.interactable = true;
                }
                
                cards[i].transform.GetChild(1).gameObject.SetActive(false); 

                TMP_Text m_TextComponent = cards[i].transform.GetChild(3).GetComponent<TMP_Text>();

                if (m_TextComponent != null)
                {
                    m_TextComponent.text = $"{currentLevel.ClientHappy}/3";
                }
                if (currentLevel.isGold)
                {
                    Image cardImage = cards[i].transform.GetChild(0).GetComponent<Image>();
                    if (cardImage != null)
                    {
                        cardImage.color = new Color(1f, 0.84f, 0f, 1f);
                    }
                }
            }
            if (currentLevel.isCompleted)
            {
                int lastChildIndex = cards[i].transform.childCount - 1;
                cards[i].transform.GetChild(lastChildIndex).gameObject.SetActive(true);
            }
        }
    }
}
