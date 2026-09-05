using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class CheckFullHouse : MonoBehaviour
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
        // Full House候補を探す
        // ======================================

        FullHouseResult result = FindBestFullHouse(hand);

        if (result == null)
        {
            Debug.Log("Full Houseの候補が見つかりませんでした");
            return;
        }


        // ======================================
        // 必要カードを表示
        // ======================================

        DisplayRequiredCards(result.requiredCards);


        // ======================================
        // 不要カードを表示
        // ======================================

        DisplayUnnecessaryCards(result.unnecessaryCards);


        Debug.Log(
            "Full Houseに必要なカード数 = "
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
    // Full House候補を探す
    // ==========================================

    private FullHouseResult FindBestFullHouse(List<Card> hand)
    {
        FullHouseResult bestResult = null;


        // ======================================
        // すべてのRankを調べる
        // ======================================

        List<Rank> ranks =
            System.Enum.GetValues(typeof(Rank))
            .Cast<Rank>()
            .ToList();


        foreach (Rank threeRank in ranks)
        {
            foreach (Rank pairRank in ranks)
            {
                // 同じRankを3枚役と2枚役に使わない
                if (threeRank == pairRank)
                    continue;


                // ----------------------------------
                // 3枚側
                // ----------------------------------

                List<Card> threeCards = hand
                    .Where(card =>
                        card.Rank == threeRank)
                    .ToList();


                // ----------------------------------
                // 2枚側
                // ----------------------------------

                List<Card> pairCards = hand
                    .Where(card =>
                        card.Rank == pairRank)
                    .ToList();


                // ----------------------------------
                // 必要なカード
                // ----------------------------------

                List<Card> requiredCards =
                    new List<Card>();


                // 3枚側に必要な枚数
                int needThree =
                    3 - threeCards.Count;


                // 2枚側に必要な枚数
                int needPair =
                    2 - pairCards.Count;


                // 3枚側の不足カード
                if (needThree > 0)
                {
                    foreach (Suit suit in
                        System.Enum.GetValues(typeof(Suit)))
                    {
                        bool hasCard = hand.Any(card =>
                            card.Rank == threeRank &&
                            card.Suit == suit);

                        if (!hasCard &&
                            needThree > 0)
                        {
                            requiredCards.Add(
                                new Card(
                                    suit,
                                    threeRank
                                )
                            );

                            needThree--;
                        }
                    }
                }


                // 2枚側の不足カード
                if (needPair > 0)
                {
                    foreach (Suit suit in
                        System.Enum.GetValues(typeof(Suit)))
                    {
                        bool hasCard = hand.Any(card =>
                            card.Rank == pairRank &&
                            card.Suit == suit);

                        if (!hasCard &&
                            needPair > 0)
                        {
                            requiredCards.Add(
                                new Card(
                                    suit,
                                    pairRank
                                )
                            );

                            needPair--;
                        }
                    }
                }


                // ==================================
                // 使わないカード
                // ==================================

                List<Card> unnecessaryCards =
                    hand.Where(card =>
                        card.Rank != threeRank &&
                        card.Rank != pairRank
                    ).ToList();


                // ==================================
                // 現在の手札で何枚使えるか
                // ==================================

                int usefulCount =
                    Mathf.Min(threeCards.Count, 3)
                    +
                    Mathf.Min(pairCards.Count, 2);


                FullHouseResult result =
                    new FullHouseResult(
                        requiredCards,
                        unnecessaryCards,
                        usefulCount
                    );


                // ==================================
                // 一番良い候補を保存
                // ==================================

                if (bestResult == null ||
                    result.usefulCount >
                    bestResult.usefulCount ||
                    (
                        result.usefulCount ==
                        bestResult.usefulCount &&
                        result.requiredCards.Count <
                        bestResult.requiredCards.Count
                    ))
                {
                    bestResult = result;
                }
            }
        }


        return bestResult;
    }


    // ==========================================
    // 必要カードを表示
    // ==========================================

    private void DisplayRequiredCards(List<Card> cards)
    {
        for (int i = 0;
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
    // Full Houseの結果
    // ==========================================

    private class FullHouseResult
    {
        public List<Card> requiredCards;
        public List<Card> unnecessaryCards;
        public int usefulCount;


        public FullHouseResult(
            List<Card> requiredCards,
            List<Card> unnecessaryCards,
            int usefulCount)
        {
            this.requiredCards = requiredCards;
            this.unnecessaryCards = unnecessaryCards;
            this.usefulCount = usefulCount;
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