using UnityEngine;

public class DialSymbol : MonoBehaviour
{
    public Sprite[] baguaSprites;
    private SpriteRenderer baguaRenderer;
    public int baguaNumber { get; private set; }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        baguaRenderer = GetComponent<SpriteRenderer>();
        baguaNumber = Random.Range(0, baguaSprites.Length);
        baguaRenderer.sprite = baguaSprites[baguaNumber];
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
