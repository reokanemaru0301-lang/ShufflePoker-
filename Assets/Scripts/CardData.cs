using UnityEngine;
using UnityEngine.EventSystems;

public class CardData : MonoBehaviour
{
    public enum Suit { Hearts, Diamonds, Clubs, Spades }
    public void OnMouseDown()
    {
        Debug.Log("カードがクリックされました");
    }
    public class Card
    {
        public Suit Suit;
        public int Rank; // 1〜13

        public Card(Suit suit, int rank)
        {
            Suit = suit;
            Rank = rank;
        }

    }
    }
