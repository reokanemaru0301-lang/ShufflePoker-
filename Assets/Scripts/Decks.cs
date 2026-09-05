using System.Collections.Generic;
using UnityEngine;

public class Decks
{
    private List<Card> cards = new List<Card>();

    public Decks()
    {
        // 52枚生成（まだ書いてなければ追加）
        foreach (Suit suit in System.Enum.GetValues(typeof(Suit)))
        {
            foreach (Rank rank in System.Enum.GetValues(typeof(Rank)))
            {
                cards.Add(new Card(suit, rank));
            }
        }
    }

    // 1枚引く
    public Card Draw()
    {
        Card card = cards[0];
        cards.RemoveAt(0);
        return card;
    }

    // 複数枚引く（これが今回追加したい部分）
    public List<Card> Draw(int amount)
    {
        List<Card> hand = new List<Card>();

        for (int i = 0; i < amount; i++)
        {
            hand.Add(Draw());
        }

        return hand;
    }
}