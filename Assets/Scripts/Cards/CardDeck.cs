using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class CardDeck : MonoBehaviour
{
    [SerializeField] private CardDeckData deckData;

    [SerializeField]
    [Min(1)]
    [Tooltip("Total cards to instantiate. Values above 52 reuse extra copies of the source deck.")]
    private int cardCount = 144;

    [SerializeField] [Tooltip("Optional prefab. If empty, a SpriteRenderer card is created at runtime.")]
    private Card cardPrefab;

    [SerializeField] private Transform spawnParent;

    [SerializeField] private Vector3 stackOffset = new Vector3(0.01f, -0.01f, 0f);

    [SerializeField] [Tooltip("Extra offset applied only to the top card so the card underneath stays visible.")]
    private Vector3 lastCardOffset = new Vector3(0f, -0.35f, 0f);

    [SerializeField] [Min(1)] [Tooltip("Only the last N cards are enabled and stacked. Cards below this are disabled.")]
    private int visibleCardThreshold = 20;

    [SerializeField] private bool shuffleOnStart = true;

    [SerializeField] private bool instantiateOnStart = true;

    private readonly List<CardData> drawPile = new List<CardData>();
    private readonly List<Card> spawnedCards = new List<Card>();

    public IReadOnlyList<CardData> DrawPile => drawPile;
    public IReadOnlyList<Card> SpawnedCards => spawnedCards;
    public int DeckCount => GetRequiredDeckCount();

    public event Action OnDeckSpawned;
    public event Action<Card> OnCardAdd;
    public event Action<Card> OnCardRemove;

    private void Awake()
    {
        if (spawnParent == null)
            spawnParent = transform;

        if (deckData == null)
            deckData = Resources.Load<CardDeckData>("Data/CardDeckData");
    }

    private void Start()
    {
        BuildDrawPile();

        if (shuffleOnStart)
            Shuffle();

        if (instantiateOnStart)
            InstantiateCards();
    }

    public void BuildDrawPile()
    {
        drawPile.Clear();

        CardData[] source = deckData != null ? deckData.Cards : null;
        if (source == null || source.Length == 0)
        {
            Debug.LogError($"{nameof(CardDeck)} is missing {nameof(CardDeckData)}.", this);
            return;
        }

        int decksNeeded = GetRequiredDeckCount();
        drawPile.Capacity = cardCount;

        for (int deckIndex = 0; deckIndex < decksNeeded && drawPile.Count < cardCount; deckIndex++)
        {
            for (int i = 0; i < source.Length && drawPile.Count < cardCount; i++)
                drawPile.Add(source[i]);
        }
    }

    [ContextMenu("Shuffle")]
    public void Shuffle()
    {
        for (int i = drawPile.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);
            (drawPile[i], drawPile[randomIndex]) = (drawPile[randomIndex], drawPile[i]);
        }
    }

    [ContextMenu("Instantiate Cards")]
    public void InstantiateCards()
    {
        ClearSpawnedCards();

        for (int i = 0; i < drawPile.Count; i++)
        {
            Card card = CreateCard(drawPile[i], i);
            spawnedCards.Add(card);
        }

        RefreshCardLayout();
        OnDeckSpawned?.Invoke();
    }

    public void Rebuild()
    {
        BuildDrawPile();
        Shuffle();
        InstantiateCards();
    }

    public void AddCard(Card card)
    {
        if (card == null)
            return;

        if (spawnedCards.Contains(card))
            return;

        Transform parent = GetDeckParent();
        card.transform.SetParent(parent, false);

        spawnedCards.Add(card);
        if (card.Data != null)
            drawPile.Add(card.Data);

        RefreshCardLayout();
        OnCardAdd?.Invoke(card);
    }

    public Card RemoveCard(Card card)
    {
        if (card == null)
            return null;

        int index = spawnedCards.IndexOf(card);
        if (index < 0)
            return null;

        spawnedCards.RemoveAt(index);
        if (index < drawPile.Count)
            drawPile.RemoveAt(index);

        card.transform.SetParent(null, true);
        card.gameObject.SetActive(true);
        RefreshCardLayout();
        OnCardRemove?.Invoke(card);
        return card;
    }

    public void ClearSpawnedCards()
    {
        for (int i = spawnedCards.Count - 1; i >= 0; i--)
        {
            if (spawnedCards[i] != null)
                Destroy(spawnedCards[i].gameObject);
        }

        spawnedCards.Clear();
    }

    private void RefreshCardLayout()
    {
        int count = spawnedCards.Count;
        int firstVisibleIndex = Mathf.Max(0, count - visibleCardThreshold);
        int visibleCount = count - firstVisibleIndex;

        for (int i = 0; i < count; i++)
        {
            Card card = spawnedCards[i];
            if (!card)
                continue;

            bool visible = i >= firstVisibleIndex;
            card.gameObject.SetActive(visible);

            if (visible)
            {
                int offsetIndex = i - firstVisibleIndex;
                card.transform.localPosition = GetStackPosition(offsetIndex, visibleCount);
                card.SetData(card.Data, offsetIndex);
            }
            else
            {
                card.transform.localPosition = Vector3.zero;
            }
        }
    }

    private Vector3 GetStackPosition(int index, int count)
    {
        Vector3 position = stackOffset * index;
        if (count > 0 && index == count - 1)
            position += lastCardOffset;

        return position;
    }

    public Vector3 GetLastCardPosition()
    {
        if (spawnedCards.Count == 0)
            return transform.position;

        return spawnedCards[spawnedCards.Count - 1].transform.position;
    }


    private Transform GetDeckParent()
    {
        return spawnParent != null ? spawnParent : transform;
    }

    private Card CreateCard(CardData data, int index)
    {
        Transform parent = GetDeckParent();
        Card card = cardPrefab != null
            ? Instantiate(cardPrefab, parent)
            : CreateRuntimeCard(parent);

        card.SetData(data, index);
        return card;
    }

    private static Card CreateRuntimeCard(Transform parent)
    {
        GameObject cardObject = new GameObject("Card", typeof(SpriteRenderer), typeof(Card));
        cardObject.transform.SetParent(parent, false);
        return cardObject.GetComponent<Card>();
    }

    private int GetRequiredDeckCount()
    {
        int sourceCount = deckData != null && deckData.Cards != null ? deckData.Cards.Length : 0;
        if (sourceCount <= 0)
            return 0;

        return Mathf.CeilToInt(cardCount / (float)sourceCount);
    }
}