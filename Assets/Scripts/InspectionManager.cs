using UnityEngine;
using TMPro;

public class InspectionManager : MonoBehaviour
{
    public GameObject[] cases;
    public TextMeshProUGUI feedbackText;
    public GameObject acceptButton;
    public GameObject rejectButton;
    public GameObject restartButton;

    // true = should be ACCEPTED, false = should be REJECTED
    private bool[] correctAnswers = { true, false, false };

    private int currentCase = 0;
    private int score = 0;
    private bool finished = false;

    void Start()
    {
        RestartGame();
    }

    public void OnAcceptPressed()
    {
        CheckAnswer(true);
    }

    public void OnRejectPressed()
    {
        CheckAnswer(false);
    }

    public void RestartGame()
    {
        currentCase = 0;
        score = 0;
        finished = false;
        feedbackText.text = "Inspect the part, then choose";
        acceptButton.SetActive(true);
        rejectButton.SetActive(true);
        restartButton.SetActive(false);
        ShowCase(0);
    }

    void CheckAnswer(bool playerAccepted)
    {
        if (finished) return;

        if (playerAccepted == correctAnswers[currentCase])
        {
            score++;
            feedbackText.text = "Correct!";
        }
        else
        {
            feedbackText.text = "Wrong!";
        }

        currentCase++;

        if (currentCase >= cases.Length)
        {
            finished = true;
            ShowCase(-1);
            feedbackText.text += "\nFinal score: " + score + " / " + cases.Length;
            acceptButton.SetActive(false);
            rejectButton.SetActive(false);
            restartButton.SetActive(true);
        }
        else
        {
            ShowCase(currentCase);
        }
    }

    void ShowCase(int index)
    {
        for (int i = 0; i < cases.Length; i++)
        {
            cases[i].SetActive(i == index);
        }
    }
}