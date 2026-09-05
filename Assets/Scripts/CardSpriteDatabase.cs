using System;
using UnityEngine;

public class CardSpriteDatabase : MonoBehaviour
{
    public static CardSpriteDatabase Instance;

    private void Awake()
    {
        Instance = this;
    }

    public Sprite GetSprite(Card card)
    {
        int suitIndex = (int)card.Suit;
        int rankIndex = (int)card.Rank - 2;

        int spriteIndex = suitIndex * 13 + rankIndex;

        return cardSprites[spriteIndex];
    }

    public Sprite[] cardSprites;
}
