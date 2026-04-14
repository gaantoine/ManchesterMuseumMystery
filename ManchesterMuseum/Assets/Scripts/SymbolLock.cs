using UnityEngine;

public class SymbolLock : MonoBehaviour
{

    [SerializeField] private string UnlockCode;
    [SerializeField] private ButtonSymbol[] symbolButtons;
    private string currentLockCombination;

    public GameObject NextQuestStep;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentLockCombination = string.Empty;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AttemptUnlock()
    {
        if (GetCurrentLockCombination() == UnlockCode)
        {
            Debug.Log("Success!  Current lock combination of " + currentLockCombination + " matches unlock code of " + UnlockCode);
            Instantiate(NextQuestStep);
            gameObject.SetActive(false);
        }
        else
        {
            Debug.Log("Fail!  Current lock combination of " + currentLockCombination + " does not match unlock code of " + UnlockCode);
        }
    }

    private string GetCurrentLockCombination()
    {
        currentLockCombination = string.Empty;

        foreach (ButtonSymbol button in symbolButtons)
        {
            currentLockCombination += button.GetSymbolValue().ToString();
        }
        Debug.Log("Current Lock Combination is " + currentLockCombination);

        return currentLockCombination;
    }
}
