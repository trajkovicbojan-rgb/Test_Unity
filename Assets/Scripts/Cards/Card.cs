using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class Card : MonoBehaviour
{
    [SerializeField]
    private SpriteRenderer spriteRenderer;

    public CardData Data { get; private set; }

    private void Awake()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void SetData(CardData data, int sortingOrder = 0)
    {
        Data = data;

        if (!spriteRenderer)
            spriteRenderer = GetComponent<SpriteRenderer>();

        spriteRenderer.sprite = data?.CardImage;
        spriteRenderer.sortingOrder = sortingOrder;
        gameObject.name = data == null ? "Card" : $"{data.Rank} of {data.Suit}";
    }
}
