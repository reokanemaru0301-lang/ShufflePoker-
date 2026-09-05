using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class CheckThreeOfAKind : MonoBehaviour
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
        // 一番3枚揃いに近いRankを探す
        // ======================================

        var rankGroup = hand
            .GroupBy(card => card.Rank)
            .OrderByDescending(group => group.Count())
            .First();


        Rank targetRank = rankGroup.Key;

        int currentCount = rankGroup.Count();


        Debug.Log(
            "Three of a Kind候補 = "
            + targetRank
            + " / "
            + currentCount
            + "枚"
        );


        // ======================================
        // 必要なカード
        // ======================================

        List<Card> requiredCards =
            new List<Card>();


        int needCount = 3 - currentCount;


        if (needCount > 0)
        {
            foreach (Suit suit in
                System.Enum.GetValues(typeof(Suit)))
            {
                bool hasCard = hand.Any(
                    card =>
                        card.Rank == targetRank &&
                        card.Suit == suit
                );


                if (!hasCard && needCount > 0)
                {
                    requiredCards.Add(
                        new Card(
                            suit,
                            targetRank
                        )
                    );

                    needCount--;
                }
            }
        }


        // ======================================
        // 不要なカード
        // ======================================

        List<Card> unnecessaryCards =
            hand.Where(
                card => card.Rank != targetRank
            ).ToList();


        // ======================================
        // 画像表示
        // ======================================

        DisplayRequiredCards(requiredCards);

        DisplayUnnecessaryCards(
            unnecessaryCards
        );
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
                    GetCurrentCardSprite(
                        cards[i]
                    );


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

    private Sprite GetCurrentCardSprite(
        Card card)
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