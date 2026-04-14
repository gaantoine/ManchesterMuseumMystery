using UnityEngine;

public class AnimalMathInput : MonoBehaviour
{
    public string correctAnswer;
    private string inputText; 
    public bool hasCorrectAnswer { get; private set; }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void CheckAnswer(string inputString)
    {
        inputText = inputString.Trim().ToLower();
        Debug.Log("Input Text is: " + inputText);
        if (inputText == correctAnswer)
        {
            hasCorrectAnswer = true;
            Debug.Log("Input text " + inputText + " matches correct answer of " + correctAnswer);
        }
        else
        {
            hasCorrectAnswer = false;
            Debug.Log("Input text " + inputText + " does not match correct answer of " + correctAnswer);
        }
    }
}
