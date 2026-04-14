using UnityEngine;

public class AnimalCypherInput : MonoBehaviour
{
    public string correctCypher;
    private string inputCypher; 
    public bool hasCorrectCypher { get; private set; }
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
        inputCypher = inputString.Trim().ToLower();
        Debug.Log("Input Text is: " + inputCypher);
        if (inputCypher == correctCypher)
        {
            hasCorrectCypher = true;
            Debug.Log("Input text " + inputCypher + " matches correct answer of " + correctCypher);
        }
        else
        {
            hasCorrectCypher = false;
            Debug.Log("Input text " + inputCypher + " does not match correct answer of " + correctCypher);
        }
    }
}
