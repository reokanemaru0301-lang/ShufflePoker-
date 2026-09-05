using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class TitleUI : MonoBehaviour
{
    [SerializeField]
    TMP_Text coinText;

    [SerializeField]
    TMP_Text betText;

    [SerializeField]
    private TMP_Text exchangeText;

    // ==============================
    // 納金モード用UI
    // ==============================

    [Header("納金モードUI")]

    [SerializeField]
    private TMP_Text targetText;

    [SerializeField]
    private TMP_Text paidText;

    [SerializeField]
    private TMP_Text paymentText;
    [SerializeField]
    private TMP_Text remainingTurnText;

    [Header("Slider")]

    [SerializeField]
    private Slider betSlider;

    [SerializeField]
    private Slider paymentSlider;
    public int TotalWinCoin = 0;


    void Start()
    {
        InitializeSliders();

        Refresh();
    }


    // ==============================
    // UI更新
    // ==============================

    void Refresh()
    {
        PokerGameManager manager =
            PokerGameManager.Instance;

        // 所持コイン
        coinText.text =
            $"所持コイン：{manager.Coin}";

        // 掛け金
        betText.text =
            $"賭け：{manager.Bet}";
        // 交換回数
        exchangeText.text =
    $"交換回数：{manager.ExchangeCount}";

        // ==============================
        // 納金モード
        // ==============================

        if (manager.IsPaymentMode)
        {
            targetText.text =
                $"目標金額：{manager.TargetCoin}";

            paidText.text =
                $"納金済み：{manager.PaidCoin}";

            paymentText.text =
                $"納金額：{manager.PaymentAmount}";
            remainingTurnText.text =
                $"残りターン：{manager.RemainingPaymentGameCount}";

        }
        else
        {
            targetText.text = "";
            paidText.text = "";
            paymentText.text = "";
            remainingTurnText.text = "";
        }
    }


    // ==============================
    // 掛け金 ＋
    // ==============================

    public void Plus()
    {
        PokerGameManager manager = PokerGameManager.Instance; if (manager.Bet < manager.Coin) { manager.Bet++; }
        InitializeSliders();
        Refresh();
    }


    // ==============================
    // 掛け金 －
    // ==============================

    public void Minus()
    {
        if (PokerGameManager.Instance.Bet > 1)
        {
            PokerGameManager.Instance.Bet--;
        }

        Refresh();
    }
    public void BuyExchange()
    {
        PokerGameManager manager =
            PokerGameManager.Instance;
        if (manager.Coin >= 6)
        {
            // 5コイン消費
            manager.Coin -= 5;

            // 交換回数を1増やす
            manager.ExchangeCount++;

            Debug.Log(
                $"交換回数：{manager.ExchangeCount}"
            );
        }

        // スライダーを更新
        InitializeSliders();

        // UIを更新
        Refresh();
    }


    // ==============================
    // 納金額 ＋
    // ==============================

    public void PaymentPlus()
    {
        PokerGameManager.Instance.AddPaymentAmount(1);

        Refresh();
    }


    // ==============================
    // 納金額 －
    // ==============================

    public void PaymentMinus()
    {
        PokerGameManager.Instance.AddPaymentAmount(-1);

        Refresh();
    }


    // ==============================
    // ポーカー開始
    // ==============================

    public void StartPoker()
    {
        PokerGameManager manager =
            PokerGameManager.Instance;



        // ==============================
        // 納金モード
        // ==============================

        if (manager.IsPaymentMode)
        {
            // ターンが残っているか確認
            if (manager.RemainingPaymentGameCount <= 0)
            {
                Debug.Log("残りターンがありません");
                SceneManager.LoadScene("GameOverScene");
                return;
            }

            // 納金
            manager.Coin -=
     manager.PaymentAmount;

            manager.PaidCoin +=
                manager.PaymentAmount;

            Debug.Log(
                $"納金しました：{manager.PaidCoin} / {manager.TargetCoin}"
            );


            // ==============================
            // 目標達成確認
            // ==============================

            if (manager.IsPaymentComplete())
            {
                Debug.Log("目標達成！");

                manager.NextPaymentStage();

                Debug.Log(
                    $"次の目標：{manager.TargetCoin} " +
                    $"ステージ：{manager.PaymentStage}"
                );
            }

            // 納金額リセット
            manager.PaymentAmount = 0;
        }


        // ==============================
        // 掛け金を支払う
        // ==============================

        manager.Coin -=
            manager.Bet;
        // ==============================
        // ポーカーシーンへ
        // ==============================

        SceneManager.LoadScene(
            "PokerScene"
        );
    }
    void InitializeSliders()
    {
        PokerGameManager manager =
            PokerGameManager.Instance;

        // 掛け金
        betSlider.minValue = 1;
        betSlider.maxValue = Mathf.Max(1, manager.Coin);
        betSlider.value = manager.Bet;

        // 納金額
        paymentSlider.minValue = 0;

        int maxPayment =
            Mathf.Min(
                manager.Coin,
                manager.TargetCoin - manager.PaidCoin
            );

        paymentSlider.maxValue =
            Mathf.Max(0, maxPayment);

        paymentSlider.value =
            manager.PaymentAmount;
    }
    public void Pay()
    {
        PokerGameManager manager =
            PokerGameManager.Instance;
        int maxPayment = manager.Coin - 1;

        if (manager.PaymentAmount > maxPayment)
        {
            manager.PaymentAmount = maxPayment;
        }

        // 納金モードではない
        if (!manager.IsPaymentMode)
        {
            return;
        }

        // 残りターンがない
        if (manager.RemainingPaymentGameCount <= 0)
        {
            Debug.Log("残りターンがありません");
            return;
        }

        // 納金額が0以下
        if (manager.PaymentAmount <= 0)
        {
            Debug.Log("納金額が0です");
            return;
        }

        // コイン不足
        if (manager.PaymentAmount > manager.Coin)
        {
            Debug.Log("コインが足りません");
           
        }
        // ==============================
        // 納金額を調整
        // ==============================

        //if (manager.PaymentAmount > maxPayment)
        {
           // manager.PaymentAmount = maxPayment;
        }

        // ==============================
        // 納金
        // ==============================
        int paymentAmount = manager.PaymentAmount;

        manager.Coin -=
            manager.PaymentAmount;

        manager.PaidCoin +=
            manager.PaymentAmount;

        Debug.Log(
            $"納金しました：{manager.PaymentAmount}"
        );

        
        // ==============================
        // 1ターン消費
        // ==============================



        // ==============================
        // 目標達成確認
        // ==============================

        if (manager.IsPaymentComplete())
        {
            Debug.Log("目標達成！");

            manager.NextPaymentStage();

            Debug.Log(
                $"次の目標：{manager.TargetCoin}" +
                $" / ステージ：{manager.PaymentStage}"
            );
        }


        // ==============================
        // 納金額をリセット
        // ==============================

        manager.PaymentAmount = 0;


        // ==============================
        // UI更新
        // ==============================

        InitializeSliders();

        Refresh();
    }

    // ==============================
    // 掛け金Slider
    // ==============================

    public void OnBetSliderChanged(float value)
    {

        PokerGameManager manager =
            PokerGameManager.Instance;

        manager.Bet =
            Mathf.RoundToInt(value);

        betText.text = manager.Bet.ToString();
        Refresh();
    }


    // ==============================
    // 納金Slider
    // ==============================

    public void OnPaymentSliderChanged(float value)
    {
        PokerGameManager manager =
            PokerGameManager.Instance;

        manager.PaymentAmount =
            Mathf.RoundToInt(value);

        Refresh();
    }

}