using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class GameUIManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameLogic gameLogic;
    [Header("UI")]
    [SerializeField] private Button[] numberButtons;
    [SerializeField] private TMP_Text resultText;

    [Header("Settings")]
    [SerializeField] private float resultDelay = 2f;

    private void Start()
    {
        StartNewGame();
    }

    public void StartNewGame()
    {
        resultText.text = "";

        List<int> numbers = gameLogic.GenerateGameNumbers();

        for (int i = 0; i < numberButtons.Length; i++)
        {
            int number = numbers[i]; 

            var textComp = numberButtons[i].GetComponentInChildren<TMPro.TMP_Text>();
            textComp.text = number.ToString();

            numberButtons[i].interactable = true;

            numberButtons[i].onClick.RemoveAllListeners();

            int capturedNumber = number;
            numberButtons[i].onClick.AddListener(() => OnNumberSelected(capturedNumber));
        }
    }

    private void OnNumberSelected(int number)
    {
        foreach (Button btn in numberButtons)
            btn.interactable = false;

        StartCoroutine(ShowResultWithDelay(number));
    }

    private IEnumerator ShowResultWithDelay(int chosenNumber)
    {
        SoundManager.Instance.PlayWaiting();

        yield return new WaitForSeconds(resultDelay);

        bool isCorrect = gameLogic.CheckAnswer(chosenNumber);

        if (isCorrect)
        {
            resultText.text = "YOU WIN!";
            SoundManager.Instance.PlayWin();
        }
        else
        {
            resultText.text = "YOU LOSE!";
            SoundManager.Instance.PlayFailure();
        }

        yield return new WaitForSeconds(2f);

        StartNewGame();
    }
}