using UnityEngine;

public class DialChecker : MonoBehaviour
{
    private PuzzleDial puzzleDial;
    private DialSymbol dialSymbol;
    public bool DialAndSymbolMatch { get; private set; }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        puzzleDial = GetComponentInChildren<PuzzleDial>(true);
        dialSymbol = GetComponentInChildren<DialSymbol>(true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void CheckForMatch()
    {
        if (puzzleDial.CurrentHeading == dialSymbol.baguaNumber)
        {
            DialAndSymbolMatch = true;
        }
        else
        {
            DialAndSymbolMatch = false;
        }
        Debug.Log("Dial and Symbol match: " + DialAndSymbolMatch);
    }
}
