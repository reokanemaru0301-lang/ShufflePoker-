using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class CheckStraight : MonoBehaviour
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

        StraightResult result = FindBestStraight(hand);

        if (result == null)
        {
            Debug.Log("Straightの候補が見つかりませんでした");
            return;
        }

        DisplayRequiredCards(result.requiredCards);

        DisplayUnnecessaryCards(result.unnecessaryCards);

        Debug.Log(
            "Straightに必要なカード数 = "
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
    // 一番Straightに近い組み合わせを探す
    // ==========================================

    private StraightResult FindBestStraight(List<Card> hand)
    {
        StraightResult bestResult = null;

        // --------------------------------------
        // 通常のStraight
        // A2345以外
        // --------------------------------------

        for (int start = 2; start <= 10; start++)
        {
            List<Rank> targetRanks = new List<Rank>();

            for (int i = 0; i < 5; i++)
            {
                targetRanks.Add(
                    ValueToRank(start + i)
                );
            }

            StraightResult result =
                CreateStraightResult(
                    hand,
                    targetRanks
                );

            if (IsBetterResult(result, bestResult))
            {
                bestResult = result;
            }
        }


        // --------------------------------------
        // A,2,3,4,5
        // --------------------------------------

        List<Rank> lowAceRanks = new List<Rank>
        {
            Rank.Ace,
            Rank.Two,
            Rank.Three,
            Rank.Four,
            Rank.Five
        };

        StraightResult lowAceResult =
            CreateStraightResult(
                hand,
                lowAceRanks
            );

        if (IsBetterResult(
            lowAceResult,
            bestResult))
        {
            bestResult = lowAceResult;
        }


        return bestResult;
    }


    // ==========================================
    // Straight候補を作る
    // ==========================================

    private StraightResult CreateStraightResult(
        List<Card> hand,
        List<Rank> targetRanks)
    {
        List<Card> usefulCards = new List<Card>();

        List<Card> requiredCards = new List<Card>();

        List<Card> unnecessaryCards =
            new List<Card>();


        // --------------------------------------
        // 現在持っている必要なRankを探す
        // --------------------------------------

        foreach (Rank rank in targetRanks)
        {
            Card card = hand.FirstOrDefault(
                c => c.Rank == rank
            );

            if (card != null)
            {
                usefulCards.Add(card);
            }
            else
            {
                // --------------------------------
                // 足りないRank
                // --------------------------------

                // そのRankならどのSuitでもOKなので、
                // 代表として1枚作る
                Suit suit = GetSuitableSuit(
                    hand,
                    rank
                );

                requiredCards.Add(
                    new Card(
                        suit,
                        rank
                    )
                );
            }
        }


        // --------------------------------------
        // Straightに使えないカード
        // --------------------------------------

        foreach (Card card in hand)
        {
            if (!targetRanks.Contains(card.Rank))
            {
                unnecessaryCards.Add(card);
            }
        }


        return new StraightResult(
            requiredCards,
            unnecessaryCards,
            usefulCards.Count
        );
    }


    // ==========================================
    // 結果の良し悪し
    // ==========================================

    private bool IsBetterResult(
        StraightResult newResult,
        StraightResult currentResult)
    {
        if (newResult == null)
            return false;

        if (currentResult == null)
            return true;


        // まず現在の手札を何枚使えるか
        if (newResult.usefulCount >
            currentResult.usefulCount)
        {
            return true;
        }

        if (newResult.usefulCount <
            currentResult.usefulCount)
        {
            return false;
        }


        // 同じ枚数なら、
        // 必要カードが少ない方
        return newResult.requiredCards.Count <
               currentResult.requiredCards.Count;
    }


    // ==========================================
    // 足りないRankのSuitを決める
    // ==========================================

    private Suit GetSuitableSuit(
        List<Card> hand,
        Rank rank)
    {
        // まず♠を使用
        // 同じRankのカードはデッキ上1枚なので、
        // SuitはどれでもOK

        foreach (Suit suit in
            System.Enum.GetValues(typeof(Suit)))
        {
            bool alreadyUsed = hand.Any(
                card =>
                    card.Rank == rank &&
                    card.Suit == suit
            );

            if (!alreadyUsed)
            {
                return suit;
            }
        }

        return Suit.Spade;
    }


    // ==========================================
    // 数字をRankに変換
    // ==========================================

    private Rank ValueToRank(int value)
    {
        switch (value)
        {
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

            case 11:
                return Rank.Jack;

            case 12:
                return Rank.Queen;

            case 13:
                return Rank.King;

            case 14:
                return Rank.Ace;

            default:
                return Rank.Ace;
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
    // Straightの結果
    // ==========================================

    private class StraightResult
    {
        public List<Card> requiredCards;

        public List<Card> unnecessaryCards;

        public int usefulCount;


        public StraightResult(
            List<Card> requiredCards,
            List<Card> unnecessaryCards,
            int usefulCount)
        {
            this.requiredCards =
                requiredCards;

            this.unnecessaryCards =
                unnecessaryCards;

            this.usefulCount =
                usefulCount;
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