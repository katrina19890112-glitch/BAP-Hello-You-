using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class PinchZoom : MonoBehaviour
{
    public Camera cam;
    public float minZoom = 2f;
    public float maxZoom = 30f;
    public float zoomSpeed = 0.01f;
    public Slider zoomSlider;
    public float positionSpeed = 0.015f;
    bool haut = false;
    float maxHaut = -18.5f;
    bool bas = false;
    float maxBas = 18.5f;
    bool droite = false;
    float maxDroite = -8f;
    bool gauche = false;
    float maxGauche = 8f;

    void Start()
    {
        if (cam == null)
            cam = Camera.main;

        zoomSlider.minValue = minZoom;
        zoomSlider.maxValue = maxZoom;
        zoomSlider.value = cam.orthographic ? cam.orthographicSize : cam.fieldOfView;
        zoomSlider.onValueChanged.AddListener(SetZoom);
    }

    void Update()
    {
        if (Input.touchCount == 2)
        {
            Touch t0 = Input.GetTouch(0);
            Touch t1 = Input.GetTouch(1);

            Vector2 prev0 = t0.position - t0.deltaPosition;
            Vector2 prev1 = t1.position - t1.deltaPosition;

            float prevMagnitude = (prev0 - prev1).magnitude;
            float currMagnitude = (t0.position - t1.position).magnitude;
            float deltaMagnitudeDiff = prevMagnitude - currMagnitude;

            zoomSlider.value = Mathf.Clamp(
                zoomSlider.value + deltaMagnitudeDiff * zoomSpeed,
                minZoom, maxZoom);
        }

        // Vérifie si au moins un doigt touche l'écran
        if (Input.touchCount > 0)
        {
            Debug.Log("touch");
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Moved)
            {
                // Convertit la position 2D du toucher en coordonnées du monde 3D (ou 2D)
                Vector3 touchDeltaPosition = touch.deltaPosition;
                float moveSpeed = 0.01f; 
                transform.localPosition = new Vector3(touchDeltaPosition.x * moveSpeed, touchDeltaPosition.y * moveSpeed, 0);
            }
        }

        float Speed = positionSpeed * cam.orthographicSize;
        if(droite && transform.localPosition.x > maxDroite)
        {
            transform.localPosition = new Vector3(transform.localPosition.x - Speed, transform.localPosition.y, transform.localPosition.z);
        }
        else if(haut && transform.localPosition.y > maxHaut)
        {
            transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y - Speed, transform.localPosition.z);
        }
        else if(gauche && transform.localPosition.x < maxGauche)
        {
            transform.localPosition = new Vector3(transform.localPosition.x + Speed, transform.localPosition.y, transform.localPosition.z);
        }
        else if(bas && transform.localPosition.y < maxBas)
        {
            transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y + Speed, transform.localPosition.z);
        }
    }

    public void ResetZoom()
    {
        transform.localPosition = new Vector3(0, 0, 0);
        cam.orthographicSize = 20;
        cam.fieldOfView = 20;
    }

    void SetZoom(float value)
    {
        if (cam.orthographic)
            cam.orthographicSize = value;
        else
            cam.fieldOfView = value;
    }

    public void DroiteZoom()
    {
        droite = !droite;
    }
    public void BasZoom()
    {
        bas = !bas;
    }
    public void GaucheZoom()
    {
        gauche = !gauche;
    }
    public void HautZoom()
    {
        haut = !haut;
    }
}