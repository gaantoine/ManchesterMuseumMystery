using UnityEngine;

public class DialPuzzleManager : MonoBehaviour
{
    public DialChecker[] dials;
    private bool puzzleSolved;
    public GameObject NextQuestStep;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dials = GetComponentsInChildren<DialChecker>(true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void CheckIfPuzzleSolved()
    {
        foreach (DialChecker checker in dials)
        {
            if (!checker.DialAndSymbolMatch)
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
            UIManager.Instance().TextWindow.SetActive(true);
            UIManager.Instance().BaguaDialPuzzleUI.SetActive(false);
            Instantiate(NextQuestStep);
            gameObject.SetActive(false);
        }
    }
}
