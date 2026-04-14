using UnityEngine;

public class AnimalCypherPuzzleManager : MonoBehaviour
{
    private AnimalCypherInput cypherInput;
    private bool puzzleSolved;
    public GameObject NextQuestStep;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cypherInput = GetComponentInChildren<AnimalCypherInput>(true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void CheckIfPuzzleSolved()
    {
        if (!cypherInput.hasCorrectCypher)
        {
            puzzleSolved = false;
        }
        else
        {
            puzzleSolved = true;
        }
        Debug.Log("Puzzle is solved: " + puzzleSolved);
        if (puzzleSolved)
        {
            Instantiate(NextQuestStep);
            gameObject.SetActive(false);
        }
    }
}
