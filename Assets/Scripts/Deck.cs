using UnityEngine;
using System.Collections.Generic;

public class Deck : MonoBehaviour
{
    private List<Card> cards = new List<Card>();
    public List<Card> communityCards = new List<Card>();

    void Start()
    {
        CreateDeck();
        ShuffleDeck();
        //DisplayDeck();
    }

    public void CreateDeck()
    {
        cards.Clear();
        foreach (Suit suit in System.Enum.GetValues(typeof(Suit)))
        {
            foreach (Rank rank in System.Enum.GetValues(typeof(Rank)))
            {
                cards.Add(new Card(suit, rank));
            }
        }
    }

    public void ShuffleDeck()
    {
        for (int i = 0; i < cards.Count; i++)
        {
            Card temp = cards[i];
            int randomIndex = Random.Range(0, cards.Count);
            cards[i] = cards[randomIndex];
            cards[randomIndex] = temp;
        }
    }

    //public void DisplayDeck()
    //{
    //    foreach (Card card in cards)
    //    {
    //        Debug.Log(card);
    //    }
    //}

    public Card DrawCard()
    {
        if (cards.Count == 0)
        {
            Debug.LogError("Deck is empty!");
            return null;
        }

        Card drawnCard = cards[0];
        cards.RemoveAt(0);
        return drawnCard;
    }

    public void DealCommunityCards()
    {
        communityCards = new List<Card>();
        for(int i = 0; i < 5; i++)
        {
            communityCards.Add(DrawCard());
        }
    }
}
