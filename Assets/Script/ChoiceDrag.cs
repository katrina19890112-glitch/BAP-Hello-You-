using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ChoiceDrag : MonoBehaviour, IDragHandler, IEndDragHandler
{
    //drag zone(choice box)
    public RectTransform zone;
    //link with choicescatter ,defi of a container
    public ChoiceScatter owner;   
    //can be dragged or not
    public bool live;

    public void OnDrag(PointerEventData e)
    {
        //calculate transform move each frame
        if (live) transform.position += (Vector3)e.delta;
    }

    public void OnEndDrag(PointerEventData e)
    {
        //check if a choice can be dragged, if cant, break immediately
        if (!live || !RectTransformUtility.RectangleContainsScreenPoint(zone, e.position, e.pressEventCamera)) return;
        //if can, drag and make choice back to where they default are
        live = false;
        Restore();
        owner.Docked();   
    }

    //restore methode, make choice back to the original place, reset and active animation
    public void Restore()
    {
        live = false;
        transform.localScale = Vector3.one;
        transform.localRotation = Quaternion.identity;
        ((RectTransform)transform).anchoredPosition = Vector2.zero;
        GetComponent<Animator>().enabled = true;
    }

    //some defence for choice, when choice box is disabled, restore them all manually
    void OnDisable()
    {
        Restore();
        GetComponent<Button>().interactable = true;
    }
}