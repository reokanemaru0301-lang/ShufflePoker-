using System.Collections.Generic;
using TMPro;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PokerGame : MonoBehaviour
{
    private const bool V = false;
    [SerializeField]
    private CardView[] cardViews;

    private Deck deck;

    private List<Card> playerHand;

    [SerializeField]
    private TMP_Text resultText;

    [SerializeField]
    private TMP_Text ExchangeCountText;

    [SerializeField]
    private int maxExchangeCount = 1;
    [SerializeField]
    private TMP_Text BetText;
    [SerializeField]
    private GameObject returnButton;
    [SerializeField]
    private Button exchangeButton;
    [SerializeField]
    private Button checkButton;
    [SerializeField]
    private int remainingExchange;
    [SerializeField]
    private AudioSource audioSource;

    [SerializeField]
    private AudioClip cardFlipSE;
    [SerializeField]
    private AudioClip coinSE;


    void Start()
    {
        deck = new Deck();

        deck.Shuffle();

        playerHand = deck.Draw(5);
        SortHand();
      
        UpdateCards();
        

        PlayCardSound();

        remainingExchange =
PokerGameManager.Instance.ExchangeCount;

        UpdateExchangeText();
        BetText.text =
$"賭け：{PokerGameManager.Instance.Bet}";
        returnButton.SetActive(false);
        exchangeButton.interactable = true;
        checkButton.interactable = true;
    }



    void UpdateCards()
    {
        for (int i = 0; i < 5; i++)
        {
            cardViews[i].SetCard(
                playerHand[i],
                playerHand[i].Sprite
            );
        }
    }
    void SortHand()
    {
        playerHand.Sort((a, b) =>
        {
            return ((int)b.Rank).CompareTo((int)a.Rank);
        });
    }


    public void Exchange()
    {
        if (remainingExchange <= 0)
        {
            Debug.Log("交換回数がありません");
            return;
        }

        bool changed = false;

        for (int i = 0; i < 5; i++)
        {
            if (cardViews[i].Selected)
            {
                playerHand[i] = deck.Draw();

                cardViews[i].Deselect();

                changed = true;
            }
        }

        if (changed)
        {
            // 手札を数字の高い順に並べる
            SortHand();

            // 並べ替えた手札を表示
            UpdateCards();

            PlayCardSound();

            remainingExchange--;

            UpdateExchangeText();
        }
    }
    public void CheckResult()
    {
        Pokeryaku.PokerHand result =
        HandEvaluator.Evaluate(
            playerHand
        );
        PokerGameManager manager =
     PokerGameManager.Instance;
        manager.UsePaymentGameCount();
        manager.PaymentAmount = 0;
        int payout =
            PayoutTable.Payouts[result];


        int reward =
            payout *
            PokerGameManager.Instance.Bet;
        PokerGameManager.Instance.TotalWinCoin += reward;

        PokerGameManager.Instance.Coin += reward;
        if (result != Pokeryaku.PokerHand.HighCard)
        {
            PokerGameManager.Instance.AddWinCoin(reward);

            PlayCoinSound();
        }


        resultText.text =
            $"役：{result}\n" +
            $"獲得：+{reward}\n";
        returnButton.SetActive(true);
        exchangeButton.interactable =
               false;

        checkButton.interactable =
            V;
        bool gameOver =
    result ==
    Pokeryaku.PokerHand.HighCard
    &&
    PokerGameManager.Instance.Coin <= 0;

        if (gameOver)
        {
            SceneManager.LoadScene(
                "GameOverScene"
            );

            return;
        }

        returnButton.SetActive(true);

    }
    void UpdateExchangeText()
    {
        ExchangeCountText.text =
            $"残り交換回数：{remainingExchange}";
    }
    public void ReturnTitle()
    {
        PokerGameManager.Instance.ExchangeCount = 1;
        SceneManager.LoadScene(
            "TitleScene"
        );
    }
    void PlayCoinSound()
    {
        if (
            audioSource != null &&
            coinSE != null
        )
        {
            audioSource.PlayOneShot(
                coinSE
            );
        }
    }
    void PlayCardSound()
    {
        if (
            audioSource != null &&
            cardFlipSE != null
        )


        {
            audioSource.PlayOneShot(
                cardFlipSE
            );
        }

    }
}