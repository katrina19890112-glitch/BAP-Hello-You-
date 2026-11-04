using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; // Obligatoire pour manipuler les composants Image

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
        for (int i = 0; i < cards.Count; i++)
        {
            if (i >= levelManager.instance.levelsList.Count) break;

            if (levelManager.instance.levelsList[i].isUnlocked)
            {
                cards[i].GetComponent<CanvasGroup>().interactable = true;
                
                cards[i].transform.GetChild(1).gameObject.SetActive(false); 
                
                if (levelManager.instance.levelsList[i].isGold)
                {
                    Image cardImage = cards[i].transform.GetChild(0).GetComponent<Image>();
                    if (cardImage != null)
                    {
                        cardImage.color = new Color(1f, 0.84f, 0f, 1f);
                    }
                }
            }
            
            if (levelManager.instance.levelsList[i].isCompleted)
            {
                cards[i].transform.GetChild(cards[i].transform.childCount - 1).gameObject.SetActive(true);
            }
        }
    }
}
