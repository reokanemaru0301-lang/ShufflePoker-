using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class CheckStraightFlush : MonoBehaviour
{
    [Header("現在の手札5枚")]
    [SerializeField] private CardView[] cardViews;

    [Header("必要なカード")]
    [SerializeField] private Image[] requiredCardImages;

    [Header("不要なカード")]
    [SerializeField] private Image[] unnecessaryCardImages;

    [Header("カードSprite一覧")]
    [SerializeField] private CardSpriteData[] cardSprites;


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

        // 一番完成に近いStraight Flushを探す
        StraightFlushResult result = FindBestStraightFlush(hand);

        if (result == null)
        {
            Debug.Log("Straight Flushの候補が見つかりませんでした");
            return;
        }

        // 必要なカードを表示
        DisplayRequiredCards(result.requiredCards);

        // 不要なカードを表示
        DisplayUnnecessaryCards(result.unnecessaryCards);

        Debug.Log(
            "Straight Flushに必要なカード数 = "
            + result.requiredCards.Count
        );
    }


    // ==========================================
    // 現在の手札を取得
    // ==========================================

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


    // ==========================================
    // Straight Flush候補を探す
    // ==========================================

    private StraightFlushResult FindBestStraightFlush(List<Card> hand)
    {
        StraightFlushResult bestResult = null;

        foreach (Suit suit in System.Enum.GetValues(typeof(Suit)))
        {
            List<Card> suitedCards = hand
                .Where(card => card.Suit == suit)
                .ToList();

            if (suitedCards.Count == 0)
                continue;


            // A,2,3,4,5 ～ 10,J,Q,K,A の
            // 全Straightパターンを確認
            for (int start = 1; start <= 10; start++)
            {
                List<Rank> targetRanks = new List<Rank>();

                for (int i = 0; i < 5; i++)
                {
                    int value = start + i;

                    Rank rank = ValueToRank(value);

                    targetRanks.Add(rank);
                }


                // 現在持っている枚数
                int count = suitedCards.Count(
                    card => targetRanks.Contains(card.Rank)
                );


                // 必要カード
                List<Card> requiredCards = new List<Card>();

                foreach (Rank rank in targetRanks)
                {
                    bool hasCard = suitedCards.Any(
                        card => card.Rank == rank
                    );

                    if (!hasCard)
                    {
                        requiredCards.Add(
                            new Card(suit, rank)
                        );
                    }
                }


                // このStraight Flushに使えないカード
                List<Card> unnecessaryCards =
                    hand.Where(card =>
                        card.Suit != suit ||
                        !targetRanks.Contains(card.Rank)
                    ).ToList();


                StraightFlushResult result =
                    new StraightFlushResult(
                        requiredCards,
                        unnecessaryCards,
                        count
                    );


                // 一番枚数が多い候補を採用
                if (bestResult == null ||
                    result.matchCount > bestResult.matchCount)
                {
                    bestResult = result;
                }
            }


            // --------------------------------------
            // A,2,3,4,5 のStraight Flush
            // --------------------------------------

            List<Rank> lowAceRanks = new List<Rank>
            {
                Rank.Ace,
                Rank.Two,
                Rank.Three,
                Rank.Four,
                Rank.Five
            };


            int lowAceCount = suitedCards.Count(
                card => lowAceRanks.Contains(card.Rank)
            );


            List<Card> lowAceRequired = new List<Card>();

            foreach (Rank rank in lowAceRanks)
            {
                bool hasCard = suitedCards.Any(
                    card => card.Rank == rank
                );

                if (!hasCard)
                {
                    lowAceRequired.Add(
                        new Card(suit, rank)
                    );
                }
            }


            List<Card> lowAceUnnecessary =
                hand.Where(card =>
                    card.Suit != suit ||
                    !lowAceRanks.Contains(card.Rank)
                ).ToList();


            StraightFlushResult lowAceResult =
                new StraightFlushResult(
                    lowAceRequired,
                    lowAceUnnecessary,
                    lowAceCount
                );


            if (bestResult == null ||
                lowAceResult.matchCount > bestResult.matchCount)
            {
                bestResult = lowAceResult;
            }
        }

        return bestResult;
    }


    // ==========================================
    // 数字 → Rank
    // ==========================================

    private Rank ValueToRank(int value)
    {
        switch (value)
        {
            case 1:
                return Rank.Ace;

            case 2:
                return Rank.Two;

            case 3:
                return Rank.Three;

            case 4:
                return Rank.Four;

            case 5:
                return Rank.Five;

            case 6:
                return Rank.Six;

            case 7:
                return Rank.Seven;

            case 8:
                return Rank.Eight;

            case 9:
                return Rank.Nine;

            case 10:
                return Rank.Ten;

            default:
                return Rank.Ace;
        }
    }


    // ==========================================
    // 必要カード表示
    // ==========================================

    private void DisplayRequiredCards(List<Card> cards)
    {
        for (int i = 0; i < requiredCardImages.Length; i++)
        {
            if (i < cards.Count)
            {
                Sprite sprite =
                    GetCardSprite(cards[i]);

                requiredCardImages[i].sprite = sprite;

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
    // 不要カード表示
    // ==========================================

    private void DisplayUnnecessaryCards(List<Card> cards)
    {
        for (int i = 0;
             i < unnecessaryCardImages.Length;
             i++)
        {
            if (i < cards.Count)
            {
                Sprite sprite =
                    GetCurrentCardSprite(cards[i]);

                unnecessaryCardImages[i].sprite = sprite;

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
    // Imageを消す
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
    // 結果
    // ==========================================

    private class StraightFlushResult
    {
        public List<Card> requiredCards;
        public List<Card> unnecessaryCards;
        public int matchCount;

        public StraightFlushResult(
            List<Card> requiredCards,
            List<Card> unnecessaryCards,
            int matchCount)
        {
            this.requiredCards = requiredCards;
            this.unnecessaryCards = unnecessaryCards;
            this.matchCount = matchCount;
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