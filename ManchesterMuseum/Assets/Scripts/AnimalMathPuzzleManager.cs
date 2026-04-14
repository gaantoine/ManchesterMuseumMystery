using UnityEngine;

public class AnimalMathPuzzleManager : MonoBehaviour
{
    private AnimalMathInput[] animalMathInputFields;
    private bool puzzleSolved;
    public GameObject NextQuestStep;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animalMathInputFields = GetComponentsInChildren<AnimalMathInput>(true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void CheckIfPuzzleSolved()
    {
        foreach (AnimalMathInput input in animalMathInputFields)
        {
            if (!input.hasCorrectAnswer)
            {
                puzzleSolved = false;
                break;
            }
            else
            {
                puzzleSolved = true;
            }
        }
        Debug.Log("Puzzle is solved: " + puzzleSolved);
        if (puzzleSolved)
        {
            Instantiate(NextQuestStep);
            gameObject.SetActive(false);
        }
    }
}
