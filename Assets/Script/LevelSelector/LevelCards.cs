using System.Collections.Generic;
using UnityEngine;

public class LevelCards : MonoBehaviour
{
    public List<GameObject> cards = new List<GameObject>();


    private void Start()
    {
        foreach( Transform childs in transform)
        {
            cards.Add(childs.gameObject);
        }
        CheckLevel();
    }

    private void CheckLevel()
    {
        for(int i = 0; i <= cards.Count - 1; i++)
        {
            if (levelManager.instance.levelsList[i].isUnlocked)
            {
                cards[i].GetComponent<CanvasGroup>().interactable = true;
                cards[i].transform.GetChild(1).gameObject.SetActive(false); //Desactive le cadena quand un level est débloqué, et pour ça, on désactive le premier objet de la carte du level concerné, premier enfant = cadenas sur ce prefab
            }
            if (levelManager.instance.levelsList[i].isCompleted)
            {
                cards[i].transform.GetChild(cards[i].transform.childCount - 1).gameObject.SetActive(true);  //Active le check (petit coche qui confirme qu'on a fini un niveau) en activant le dernier enfant de la carte du level qui a été complété, car ce dernier objet est la coche dans le prefab
            }
        }
    }
}
