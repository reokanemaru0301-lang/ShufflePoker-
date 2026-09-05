using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class CheckRoyalFlush : MonoBehaviour
{
    [Header("現在の手札5枚")]
    [SerializeField] private CardView[] cardViews;

    [Header("必要なカードを表示するImage")]
    [SerializeField] private Image[] requiredCardImages;

    [Header("不要なカードを表示するImage")]
    [SerializeField] private Image[] unnecessaryCardImages;

    [Header("カードSprite一覧")]
    [SerializeField] private CardSpriteData[] cardSprites;


    // Royal Flushボタンを押したときに呼ばれる
    public void Check()
    {
        ClearImages();

        List<Card> hand = GetCurrentHand();

        if (hand.Count == 0)
        {
            Debug.Log("手札が取得できませんでした");
            return;
        }

        // Royal Flushに必要なランク
        Rank[] royalRanks =
        {
            Rank.Ten,
            Rank.Jack,
            Rank.Queen,
            Rank.King,
            Rank.Ace
        };

        // 一番Royal Flushに近いスートを探す

        Suit bestSuit = default;
        int bestCount = -1;

        foreach (Suit suit in System.Enum.GetValues(typeof(Suit)))
        {
            int count = hand.Count(card =>
                card.Suit == suit &&
                royalRanks.Contains(card.Rank));

            if (count > bestCount)
            {
                bestCount = count;
                bestSuit = suit;
            }
        }


        // 必要なカードを調べる

        List<CardInfo> requiredCards = new List<CardInfo>();

        foreach (Rank rank in royalRanks)
        {
            bool hasCard = hand.Any(card =>
                card.Suit == bestSuit &&
                card.Rank == rank);

            if (!hasCard)
            {
                requiredCards.Add(
                    new CardInfo(bestSuit, rank)
                );
            }
        }

        // 不要なカードを調べる

        List<Card> unnecessaryCards = hand
            .Where(card =>
                card.Suit != bestSuit ||
                !royalRanks.Contains(card.Rank))
            .ToList();

        // 画像を表示

        DisplayRequiredCards(requiredCards);

        DisplayUnnecessaryCards(unnecessaryCards);
    }

    // 現在の手札を取得

    private List<Card> GetCurrentHand()
    {
        List<Card> hand = new List<Card>();

        foreach (CardView cardView in cardViews)
        {
            if (cardView == null)
                continue;

            Card card = cardView.GetCard();

            if (card != null)
            {
                hand.Add(card);
            }
        }

        return hand;
    }

    // 必要カードを表示

    private void DisplayRequiredCards(List<CardInfo> cards)
    {
        for (int i = 0; i < requiredCardImages.Length; i++)
        {
            if (i < cards.Count)
            {
                Sprite sprite = GetCardSprite(
                    cards[i].suit,
                    cards[i].rank
                );

                requiredCardImages[i].sprite = sprite;
                requiredCardImages[i].gameObject.SetActive(true);
            }
            else
            {
                requiredCardImages[i].gameObject.SetActive(false);
            }
        }
    }


    // 不要カードを表示

    private void DisplayUnnecessaryCards(List<Card> cards)
    {
        for (int i = 0; i < unnecessaryCardImages.Length; i++)
        {
            if (i < cards.Count)
            {
                Sprite sprite = GetCurrentCardSprite(cards[i]);

                unnecessaryCardImages[i].sprite = sprite;
                unnecessaryCardImages[i].gameObject.SetActive(true);
            }
            else
            {
                unnecessaryCardImages[i].gameObject.SetActive(false);
            }
        }
    }


    // 現在の手札からSpriteを取得

    private Sprite GetCurrentCardSprite(Card card)
    {
        foreach (CardView cardView in cardViews)
        {
            if (cardView == null)
                continue;

            Card currentCard = cardView.GetCard();

            if (currentCard == card)
            {
                return cardView.GetSprite();
            }
        }

        return null;
    }

    // 必要カードのSpriteを取得

    private Sprite GetCardSprite(Suit suit, Rank rank)
    {
        foreach (CardSpriteData data in cardSprites)
        {
            if (data.suit == suit &&
                data.rank == rank)
            {
                return data.sprite;
            }
        }

        return null;
    }

    // 画像を全部消す

    private void ClearImages()
    {
        foreach (Image image in requiredCardImages)
        {
            if (image != null)
            {
                image.sprite = null;
                image.gameObject.SetActive(false);
            }
        }

        foreach (Image image in unnecessaryCardImages)
        {
            if (image != null)
            {
                image.sprite = null;
                image.gameObject.SetActive(false);
            }
        }
    }

    // Card情報

    private class CardInfo
    {
        public Suit suit;
        public Rank rank;

        public CardInfo(Suit suit, Rank rank)
        {
            this.suit = suit;
            this.rank = rank;
        }
    }

    // Spriteとカードの対応

    [System.Serializable]
    public class CardSpriteData
    {
        public Suit suit;
        public Rank rank;
        public Sprite sprite;
    }
}