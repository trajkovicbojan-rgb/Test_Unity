using System;
using UnityEngine;

public enum CardSuit
{
    Hearts,
    Diamonds,
    Clubs,
    Spades
}

public enum CardRank
{
    Ace = 1,
    Two,
    Three,
    Four,
    Five,
    Six,
    Seven,
    Eight,
    Nine,
    Ten,
    Jack,
    Queen,
    King
}

[Serializable]
public class CardData
{
    public CardSuit Suit;
    public CardRank Rank;
    public Sprite CardImage;
}

[CreateAssetMenu(fileName = "CardDeck", menuName = "Cards/Card Deck")]
public class CardDeckData : ScriptableObject
{
    [SerializeField]
    private CardData[] cards = new CardData[52];

    public CardData[] Cards => cards;

    private void OnEnable()
    {
        GenerateCombinations();
    }

    private void GenerateCombinations()
    {
        int index = 0;

        foreach (CardSuit suit in Enum.GetValues(typeof(CardSuit)))
        {
            foreach (CardRank rank in Enum.GetValues(typeof(CardRank)))
            {
                cards[index].Suit = suit;
                cards[index].Rank = rank;

                index++;
            }
        }
    }

    public CardData GetCard(CardSuit suit, CardRank rank)
    {
        return cards[ToIndex(suit, rank)];
    }

    private static int ToIndex(CardSuit suit, CardRank rank)
    {
        return ((int)suit * 13) + ((int)rank - 1);
    }
}