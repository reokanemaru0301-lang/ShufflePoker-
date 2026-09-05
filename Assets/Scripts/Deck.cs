using System.Collections.Generic;
using UnityEngine;

public class Deck
{
    public List<Card> Draw(int amount)
    {
        List<Card> hand = new List<Card>();

        for (int i = 0; i < amount; i++)
        {
            hand.Add(Draw()); // 1枚ドローを繰り返す
        }

        return hand;
    }
    private List <Card> cards = new List<Card>();

    public Deck()
    {
        foreach (Suit suit in System.Enum.GetValues(typeof(Suit)))
        {
            foreach (Rank rank in System.Enum.GetValues(typeof(Rank)))
            {
                cards.Add(new Card(suit, rank));
            }
        }

    }

    public void Shuffle()
    {
        for (int i = 0; i < cards.Count; i++)
        {
            int randomIndex = Random.Range(i, cards.Count);

            Card temp = cards[i];
            cards[i] = cards[randomIndex];
            cards[randomIndex] = temp;
        }
    }

    public Card Draw()
    {
        Card card = cards[0];
        cards.RemoveAt(0);
        return card;
    }
}

