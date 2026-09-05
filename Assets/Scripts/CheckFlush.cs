using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class CheckFlush : MonoBehaviour
{
    [Header("現在の手札5枚")]
    [SerializeField] private CardView[] cardViews;

    [Header("必要なカード")]
    [SerializeField] private Image[] requiredCardImages;

    [Header("不要なカード")]
    [SerializeField] private Image[] unnecessaryCardImages;

    [Header("カードSprite一覧")]
    [SerializeField] private CardSpriteData[] cardSprites;


    // ==========================================
    // ボタンを押したとき
    // ==========================================

    public void Check()
    {
        List<Card> hand = GetCurrentHand();

        Debug.Log("取得した手札枚数 = " + hand.Count);

        if (hand.Count == 0)
        {
            Debug.Log("手札が取得できませんでした");
            return;
        }

        ClearImages();


        // ======================================
        // 一番多いスートを探す
        // ======================================

        var suitGroup = hand
            .GroupBy(card => card.Suit)
            .OrderByDescending(group => group.Count())
            .First();

        Suit targetSuit = suitGroup.Key;

        int currentCount = suitGroup.Count();


        Debug.Log(
            "Flush候補 = "
            + targetSuit
            + " / "
            + currentCount
            + "枚"
        );


        // ======================================
        // 必要なカードを探す
        // ======================================

        List<Card> requiredCards =
            new List<Card>();


        // デッキにある全Rankを確認
        foreach (Rank rank in
            System.Enum.GetValues(typeof(Rank)))
        {
            bool hasCard = hand.Any(
                card =>
                    card.Suit == targetSuit &&
                    card.Rank == rank
            );

            if (!hasCard)
            {
                requiredCards.Add(
                    new Card(
                        targetSuit,
                        rank
                    )
                );
            }
        }


        // ======================================
        // 不要なカードを探す
        // ======================================

        List<Card> unnecessaryCards =
            hand.Where(
                card => card.Suit != targetSuit
            ).ToList();


        // ======================================
        // 必要カードを表示
        // ======================================

        DisplayRequiredCards(requiredCards);


        // ======================================
        // 不要カードを表示
        // ======================================

        DisplayUnnecessaryCards(unnecessaryCards);
    }


    // ==========================================
    // 現在の手札を取得
    // ==========================================

    private List<Card> GetCurrentHand()
    {
        List<Card> hand =
            new List<Card>();

        foreach (CardView cardView in cardViews)
        {
            if (cardView == null)
                continue;

            Card card =
                cardView.GetCard();

            if (card != null)
            {
                hand.Add(card);
            }
        }

        return hand;
    }


    // ==========================================
    // 必要カードを表示
    // ==========================================

    private void DisplayRequiredCards(
        List<Card> cards)
    {
        for (
            int i = 0;
            i < requiredCardImages.Length;
            i++)
        {
            if (i < cards.Count)
            {
                Sprite sprite =
                    GetCardSprite(cards[i]);

                requiredCardImages[i].sprite =
                    sprite;

                requiredCardImages[i]
                    .gameObject.SetActive(true);
            }
            else
            {
                requiredCardImages[i]
                    .gameObject.SetActive(false);
            }
        }
    }


    // ==========================================
    // 不要カードを表示
    // ==========================================

    private void DisplayUnnecessaryCards(
        List<Card> cards)
    {
        for (
            int i = 0;
            i < unnecessaryCardImages.Length;
            i++)
        {
            if (i < cards.Count)
            {
                Sprite sprite =
                    GetCurrentCardSprite(cards[i]);

                unnecessaryCardImages[i].sprite =
                    sprite;

                unnecessaryCardImages[i]
                    .gameObject.SetActive(true);
            }
            else
            {
                unnecessaryCardImages[i]
                    .gameObject.SetActive(false);
            }
        }
    }


    // ==========================================
    // 現在の手札からSpriteを取得
    // ==========================================

    private Sprite GetCurrentCardSprite(Card card)
    {
        foreach (CardView cardView in cardViews)
        {
            if (cardView == null)
                continue;

            Card currentCard =
                cardView.GetCard();

            if (currentCard == card)
            {
                return cardView.GetSprite();
            }
        }

        return null;
    }


    // ==========================================
    // CardからSpriteを取得
    // ==========================================

    private Sprite GetCardSprite(Card card)
    {
        foreach (CardSpriteData data in cardSprites)
        {
            if (data.suit == card.Suit &&
                data.rank == card.Rank)
            {
                return data.sprite;
            }
        }

        return null;
    }


    // ==========================================
    // Imageをクリア
    // ==========================================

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


    // ==========================================
    // Sprite対応表
    // ==========================================

    [System.Serializable]
    public class CardSpriteData
    {
        public Suit suit;
        public Rank rank;
        public Sprite sprite;
    }
}