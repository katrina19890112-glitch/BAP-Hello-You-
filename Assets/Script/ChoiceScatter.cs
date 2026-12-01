using System.Collections;                       
using UnityEngine;
using UnityEngine.UI;

public class ChoiceScatter : MonoBehaviour
{
    [SerializeField] RectTransform dropZone;
    [SerializeField] GameObject tip;            
    [SerializeField] float tipTime = 0.5f;      
    bool pending;
    //how many choice left which are not returned
    int left;                                   

    //listen to ink to make choices pending in next question 
    public void Request() { pending = true; }

    public void Apply(int count)
    {
        if (!pending) return;
        pending = false;
        left = count;                           

        LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)transform);
        //find the field for pending around(the whole canvas for full screen)
        RectTransform canvas = (RectTransform)GetComponentInParent<Canvas>().rootCanvas.transform;
        Rect r = canvas.rect;

        for (int i = 0; i < count; i++)
        {
            Button btn = transform.GetChild(i).GetComponentInChildren<Button>(true);

            ChoiceDrag drag = btn.GetComponent<ChoiceDrag>();
            //check if button has script choicedrag, if not, then add it. set default valeurs
            if (drag == null) drag = btn.gameObject.AddComponent<ChoiceDrag>();
            drag.zone = dropZone;
            drag.owner = this;                 
            drag.live = true;

            //make that button can not be clicked, can not move
            btn.interactable = false;
            btn.GetComponent<Animator>().enabled = false;

            //make random position\scale\rotation
            btn.transform.position = canvas.TransformPoint(new Vector3(Random.Range(r.xMin, r.xMax), Random.Range(r.yMin, r.yMax), 0));
            btn.transform.localScale = Vector3.one * Random.Range(0.6f, 0.8f);
            btn.transform.localRotation = Quaternion.Euler(0, 0, Random.Range(-45f, 45f));
        }
    }

    //method listen the result of drag(and how many left)
    public void Docked()
    {
        //minus 1 and check if there are no longer choices left, if all dragged, then call coroutine finish
        if (--left == 0) StartCoroutine(Finish());
    }


    IEnumerator Finish()
    {
        yield return new WaitForSeconds(0.3f);                  

        //get all the choice button in an array
        var drags = GetComponentsInChildren<ChoiceDrag>();
        foreach (var d in drags) d.Restore();                  

        //wait for tipanim
        tip.SetActive(true);
        yield return new WaitForSeconds(tipTime);               
        tip.SetActive(false);

        //set all choice active
        foreach (var d in drags) d.GetComponent<Button>().interactable = true;   
    }
}