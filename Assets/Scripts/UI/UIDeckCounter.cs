using TMPro;
using UnityEngine;

public class UIDeckCounter : MonoBehaviour
{
    [SerializeField] private CardDeck cardDeck;
    [SerializeField] private TextMeshProUGUI counterText;
    [SerializeField] private string displayFormat = "Deck 1: {0}";

    private void OnEnable()
    {
        if (cardDeck != null)
        {
            cardDeck.OnDeckSpawned += UpdateCounter;
            cardDeck.OnCardAdd += UpdateCounter;
            cardDeck.OnCardRemove += UpdateCounter;
        }
        UpdateCounter(null);
    }

    private void UpdateCounter()
    {
        UpdateCounter(null);
    }

    private void OnDisable()
    {
        if (cardDeck)
        {
            cardDeck.OnDeckSpawned -= UpdateCounter;
            cardDeck.OnCardAdd -= UpdateCounter;
            cardDeck.OnCardRemove -= UpdateCounter;
        }
    }

    private void Start()
    {
        if (!counterText)
        {
            counterText = GetComponent<TextMeshProUGUI>();
        }
        UpdateCounter(null);
    }

    private void UpdateCounter(Card card)
    {
        if (!cardDeck || !counterText) return;

        int count = cardDeck.SpawnedCards.Count;
        counterText.text = string.Format(displayFormat, count);
    }
}
