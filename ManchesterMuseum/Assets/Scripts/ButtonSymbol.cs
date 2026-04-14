using UnityEngine;
using UnityEngine.UI;
//using UnityEngine.UIElements;

public class ButtonSymbol : MonoBehaviour
{

    public Sprite[] symbolSprites;
    private Button symbolButton;
    private Image buttonImage;
    private int symbolInt;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        symbolButton = GetComponent<Button>();
        buttonImage = GetComponent<Image>();
        symbolInt = 0;
        buttonImage.sprite = symbolSprites[symbolInt];


    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ChangeButtonValues()
    {
        symbolInt++;
        if (symbolInt == symbolSprites.Length)
        {
            symbolInt = 0;
        }
        Debug.Log("Symbol Integer is: " + symbolInt);
        buttonImage.sprite = symbolSprites[symbolInt];
    }

    public int GetSymbolValue()
    {
        return symbolInt;
    }
}
