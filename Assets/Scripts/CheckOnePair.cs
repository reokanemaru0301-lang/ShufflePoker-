using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class CheckOnePair : MonoBehaviour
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
        // すでにペアがあるか確認
        // ======================================

        List<IGrouping<Rank, Card>> pairs =
            hand
            .GroupBy(card => card.Rank)
            .Where(group => group.Count() >= 2)
            .OrderByDescending(
                group => GetRankValue(group.Key)
            )
            .ToList();


        // ======================================
        // すでにOne Pairがある場合
        // ======================================

        if (pairs.Count > 0)
        {
            Rank pairRank = pairs[0].Key;

            Debug.Log(
                "すでにOne Pairがあります: "
                + pairRank
            );


            // ペア以外を不要カードとして表示
            List<Card> unnecessaryCards =
                hand.Where(
                    card => card.Rank != pairRank
                ).ToList();


            DisplayRequiredCards(
                new List<Card>()
            );


            DisplayUnnecessaryCards(
                unnecessaryCards
            );


            return;
        }


        // ======================================
        // ペアがない場合
        // ======================================

        // 一番Rankの高いカードを
        // ペア候補にする

        Card targetCard =
            hand
            .OrderByDescending(
                card => GetRankValue(card.Rank)
            )
            .First();


        Rank targetRank =
            targetCard.Rank;


        Debug.Log(
            "One Pair候補 = "
            + targetRank
        );


        // ======================================
        // 必要なカードを探す
        // ======================================

        List<Card> requiredCards =
            new List<Card>();


        foreach (Suit suit in
            System.Enum.GetValues(typeof(Suit)))
        {
            bool hasCard =
                hand.Any(card =>
                    card.Rank == targetRank &&
                    card.Suit == suit
                );


            if (!hasCard)
            {
                requiredCards.Add(
                    new Card(
                        suit,
                        targetRank
                    )
                );

                break;
            }
        }


        // ======================================
        // 不要なカード
        // ======================================

        List<Card> unnecessaryCards2 =
            hand.Where(
                card => card.Rank != targetRank
            ).ToList();


        // ======================================
        // 表示
        // ======================================

        DisplayRequiredCards(
            requiredCards
        );

        DisplayUnnecessaryCards(
            unnecessaryCards2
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
    // Rankの強さ
    // ==========================================

    private int GetRankValue(Rank rank)
    {
        switch (rank)
        {
            case Rank.Two:
                return 2;

            case Rank.Three:
                return 3;

            case Rank.Four:
                return 4;

            case Rank.Five:
                return 5;

            case Rank.Six:
                return 6;

            case Rank.Seven:
                return 7;

            case Rank.Eight:
                return 8;

            case Rank.Nine:
                return 9;

            case Rank.Ten:
                return 10;

            case Rank.Jack:
                return 11;

            case Rank.Queen:
                return 12;

            case Rank.King:
                return 13;

            case Rank.Ace:
                return 14;

            default:
                return 0;
        }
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
    // 現在の手札からSprite取得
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
    // CardからSprite取得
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