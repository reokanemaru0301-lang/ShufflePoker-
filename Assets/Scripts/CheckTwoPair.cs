using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class CheckTwoPair : MonoBehaviour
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
        // Rankごとにグループ分け
        // ======================================

        List<IGrouping<Rank, Card>> groups =
            hand
            .GroupBy(card => card.Rank)
            .OrderByDescending(group => group.Count())
            .ThenByDescending(group => GetRankValue(group.Key))
            .ToList();


        // ======================================
        // 現在存在するペアを取得
        // ======================================

        List<IGrouping<Rank, Card>> pairs =
            groups
            .Where(group => group.Count() >= 2)
            .ToList();


        // ======================================
        // すでに2ペア以上ある場合
        // ======================================

        if (pairs.Count >= 2)
        {
            Debug.Log("すでにTwo Pairが完成しています");

            // 3枚以上の同じRankがある場合、
            // その中から2枚をTwo Pairとして使用
            Rank firstPairRank = pairs[0].Key;
            Rank secondPairRank = pairs[1].Key;

            List<Card> unnecessaryCards =
                hand.Where(card =>
                    card.Rank != firstPairRank &&
                    card.Rank != secondPairRank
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
        // ペアが1つだけある場合
        // ======================================

        if (pairs.Count == 1)
        {
            Rank firstPairRank =
                pairs[0].Key;


            // ----------------------------------
            // 2つ目のペア候補を探す
            // ----------------------------------

            List<Card> remainingCards =
                hand.Where(card =>
                    card.Rank != firstPairRank
                ).ToList();


            if (remainingCards.Count > 0)
            {
                // 一番Rankの高いカードを
                // 2つ目のペア候補にする

                Card secondPairCandidate =
                    remainingCards
                    .OrderByDescending(
                        card => GetRankValue(card.Rank)
                    )
                    .First();


                Rank secondPairRank =
                    secondPairCandidate.Rank;


                // ----------------------------------
                // 必要なもう1枚
                // ----------------------------------

                List<Card> requiredCards =
                    GetMissingCardsForPair(
                        hand,
                        secondPairRank
                    );


                // ----------------------------------
                // 不要カード
                // ----------------------------------

                List<Card> unnecessaryCards =
                    hand.Where(card =>
                        card.Rank != firstPairRank &&
                        card.Rank != secondPairRank
                    ).ToList();


                DisplayRequiredCards(
                    requiredCards
                );

                DisplayUnnecessaryCards(
                    unnecessaryCards
                );

                return;
            }
        }


        // ======================================
        // ペアが1つもない場合
        // ======================================

        // 一番Rankの高いカードを
        // 1つ目のペア候補にする

        if (hand.Count > 0)
        {
            Card firstCandidate =
                hand
                .OrderByDescending(
                    card => GetRankValue(card.Rank)
                )
                .First();


            Rank firstPairRank =
                firstCandidate.Rank;


            // 2つ目のペア候補
            Card secondCandidate =
                hand
                .Where(card =>
                    card.Rank != firstPairRank
                )
                .OrderByDescending(
                    card => GetRankValue(card.Rank)
                )
                .FirstOrDefault();


            if (secondCandidate != null)
            {
                Rank secondPairRank =
                    secondCandidate.Rank;


                // ----------------------------------
                // 必要カード
                // ----------------------------------

                List<Card> requiredCards =
                    GetMissingCardsForPair(
                        hand,
                        firstPairRank
                    );


                requiredCards.AddRange(
                    GetMissingCardsForPair(
                        hand,
                        secondPairRank
                    )
                );


                // ----------------------------------
                // 不要カード
                // ----------------------------------

                List<Card> unnecessaryCards =
                    hand.Where(card =>
                        card.Rank != firstPairRank &&
                        card.Rank != secondPairRank
                    ).ToList();


                DisplayRequiredCards(
                    requiredCards
                );

                DisplayUnnecessaryCards(
                    unnecessaryCards
                );
            }
        }
    }


    // ==========================================
    // ペアに必要なカードを取得
    // ==========================================

    private List<Card> GetMissingCardsForPair(
        List<Card> hand,
        Rank rank)
    {
        List<Card> result =
            new List<Card>();


        int count =
            hand.Count(card =>
                card.Rank == rank
            );


        int needCount =
            2 - count;


        if (needCount <= 0)
        {
            return result;
        }


        foreach (Suit suit in
            System.Enum.GetValues(typeof(Suit)))
        {
            bool hasCard =
                hand.Any(card =>
                    card.Rank == rank &&
                    card.Suit == suit
                );


            if (!hasCard && needCount > 0)
            {
                result.Add(
                    new Card(
                        suit,
                        rank
                    )
                );

                needCount--;
            }
        }


        return result;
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