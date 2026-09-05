using UnityEngine;

public enum Suit
{
    Spade,
    Heart,
    Diamond,
    Club
}

public enum Rank
{
    Two = 2,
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
    King,
    Ace
}

[System.Serializable]
public class Card
{
    public Suit Suit;
    public Rank Rank;

    public Sprite Sprite { get; private set; }

    public Card(Suit suit, Rank rank)
    {
        Suit = suit;
        Rank = rank;

        LoadSprite();
    }
    void LoadSprite()
    {
        string fileName = $"{Suit}_{(int)Rank}";

        Sprite = Resources.Load<Sprite>(
            "Cards/" + fileName
        );

        if (Sprite == null)
        {
            Debug.LogError($"画像が見つかりません: {fileName}");
        }
    }

}