using UnityEngine;

public class TrashCan : MonoBehaviour
{
    public Sprite closedSprite; 
    public Sprite openSprite;

    public bool isOpen = false;

    private SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = closedSprite;
    }

    public void OpenLid()
    {
        spriteRenderer.sprite = openSprite;
        isOpen = true;
    }

    public void CloseLid()
    {
        spriteRenderer.sprite = closedSprite;
        isOpen = false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            OpenLid(); 
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            CloseLid(); 
        }
    }
}