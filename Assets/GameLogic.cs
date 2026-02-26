using UnityEngine;
using System.Collections.Generic;

public class GameLogic : MonoBehaviour
{
    private int correctNumber;

    public int GetCorrectNumber()
    {
        return correctNumber;
    }

    public List<int> GenerateGameNumbers()
    {
        List<int> numbers = new List<int>();

        correctNumber = Random.Range(1, 100);

        numbers.Add(correctNumber);

        while (numbers.Count < 3)
        {
            int randomNumber = Random.Range(1, 100);

            if (!numbers.Contains(randomNumber))
                numbers.Add(randomNumber);
        }


        for (int i = 0; i < numbers.Count; i++)
        {
            int temp = numbers[i];
            int randomIndex = Random.Range(i, numbers.Count);
            numbers[i] = numbers[randomIndex];
            numbers[randomIndex] = temp;
        }

        return numbers;
    }

    public bool CheckAnswer(int chosenNumber)
    {
        return chosenNumber == correctNumber;
    }
}