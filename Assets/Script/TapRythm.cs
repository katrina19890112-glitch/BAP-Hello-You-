using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ButtonColorList : MonoBehaviour
{
    [SerializeField] private Button[] buttons = new Button[4];
    [SerializeField] private Color[] colors = { Color.red, Color.blue, Color.yellow, Color.magenta };
    [SerializeField] private Color flashColor = Color.green;
    [SerializeField] private Color errorColor = Color.black;
    [SerializeField] private float flashDuration = 0.4f;
    [SerializeField] private float pauseBetween = 0.2f;
    [SerializeField] private int maxRounds = 4;

    private readonly List<int> sequence = new List<int>();
    private int inputIndex;
    private bool acceptInput;

    private void Start()
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            int index = i;
            buttons[index].onClick.AddListener(() => OnButtonClicked(index));
        }

        StartGame();
    }

    private void StartGame()
    {
        StopAllCoroutines();
        sequence.Clear();
        StartCoroutine(NextRound());
    }

    private IEnumerator NextRound()
    {
        acceptInput = false;
        sequence.Add(Random.Range(0, buttons.Length));
        yield return new WaitForSeconds(0.6f);

        foreach (int index in sequence)
        {
            yield return Flash(index, flashColor);
            yield return new WaitForSeconds(pauseBetween);
        }

        inputIndex = 0;
        acceptInput = true;
    }

    private void OnButtonClicked(int index)
    {
        if (!acceptInput) return;

        if (index != sequence[inputIndex])
        {
            acceptInput = false;
            StartCoroutine(FailAndRestart(index));
            return;
        }

        StartCoroutine(Flash(index, flashColor));
        inputIndex++;

        if (inputIndex >= sequence.Count)
        {
            acceptInput = false;

            if (sequence.Count >= maxRounds)
            {
                Debug.Log("Gagné !");
                StartCoroutine(RestartAfterDelay());
                gameObject.SetActive(false);
            }
            else
            {
                StartCoroutine(NextRound());
            }
        }
    }

    private IEnumerator FailAndRestart(int index)
    {
        yield return Flash(index, errorColor);
        sequence.Clear();
        StartCoroutine(NextRound());
    }

    private IEnumerator RestartAfterDelay()
    {
        yield return new WaitForSeconds(1f);
        sequence.Clear();
        StartCoroutine(NextRound());
    }

    private IEnumerator Flash(int index, Color color)
    {
        SetColor(index, color);
        yield return new WaitForSeconds(flashDuration);
        SetColor(index, colors[index % colors.Length]);
    }

    public void SetColor(int index, Color color)
    {
        Image img = buttons[index].GetComponent<Image>();
        if (img != null) img.color = color;
    }
}