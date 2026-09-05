using UnityEngine;

public class PokerGameManager : MonoBehaviour
{
    public static PokerGameManager Instance;

    // ==============================
    // 通常のゲームデータ
    // ==============================

    public int Coin = 100;

    public int Bet = 1;

    public int ExchangeCount = 1;
    public event System.Action<int> OnTotalWinCoinChanged;


    // ==============================
    // 納金モード
    // ==============================

    [Header("納金モード設定")]

    // 納金モードかどうか
    public bool IsPaymentMode = false;

    // 現在のステージ
    public int PaymentStage = 1;

    // 目標金額
    public int TargetCoin = 100;

    // 現在までに納金した金額
    public int PaidCoin = 0;

    // 今回納金する金額
    public int PaymentAmount = 1;

    // 目標金額の倍率
    [SerializeField]
    private float targetMultiplier = 2.0f;

    // 1ステージで挑戦できる回数
    [SerializeField]
    private int maxPaymentGameCount = 5;

    // 残り挑戦回数
    public int RemainingPaymentGameCount;
    public int TotalWinCoin = 0;


    // ==============================
    // Inspectorから倍率を取得
    // ==============================

    public float TargetMultiplier
    {
        get
        {
            return targetMultiplier;
        }
    }

    public void SetTargetMultiplier(float multiplier)
    {
        targetMultiplier = multiplier;
    }


    // ==============================
    // 最大挑戦回数を取得
    // ==============================

    public int MaxPaymentGameCount
    {
        get
        {
            return maxPaymentGameCount;
        }
    }


    // ==============================
    // Awake
    // ==============================

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;

            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void AddWinCoin(int amount)
    {
        TotalWinCoin += amount;

        OnTotalWinCoinChanged?.Invoke(TotalWinCoin);
    }
    

    // ==============================
    // 納金モード開始
    // ==============================

    public void StartPaymentMode()
    {
        IsPaymentMode = true;

        PaymentStage = 1;

        TargetCoin = 100;

        PaidCoin = 0;

        PaymentAmount = 0;


    }


    // ==============================
    // 納金額を増やす
    // ==============================

    public void AddPaymentAmount(int amount)
    {
        int remainingTarget =
            TargetCoin - PaidCoin;

        int maxPayment =
            Mathf.Min(Coin, remainingTarget);

        PaymentAmount += amount;

        PaymentAmount =
            Mathf.Clamp(
                PaymentAmount,
                0,
                maxPayment
            );
    }


    // ==============================
    // 納金する
    // ==============================

    public bool Pay()
    {
        // 納金額が0以下なら納金できない
        if (PaymentAmount <= 0)
        {
            return false;
        }

        // 所持金が足りない
        if (PaymentAmount > Coin)
        {
            return false;
        }

        // 目標までの残り金額
        int remainingTarget =
            TargetCoin - PaidCoin;

        // 目標を超えないようにする
        if (PaymentAmount > remainingTarget)
        {
            PaymentAmount = remainingTarget;
        }

        // 所持金から引く
        Coin -= PaymentAmount;

        // 納金済みに追加
        PaidCoin += PaymentAmount;

        Debug.Log(
            "納金しました！ " +
            "PaidCoin=" + PaidCoin +
            " / TargetCoin=" + TargetCoin
        );

        // 目標達成
        if (PaidCoin == TargetCoin)
        {
            Debug.Log("目標達成！");

            NextPaymentStage();

            Debug.Log(
                "次の目標：" +
                TargetCoin +
                " / ステージ：" +
                PaymentStage
            );
        }

        // 納金額をリセット
        PaymentAmount = 0;

        return true;
    }


    // ==============================
    // 目標達成確認
    // ==============================

    public bool IsPaymentComplete()
    {
        return PaidCoin == TargetCoin;
    }


    // ==============================
    // 挑戦回数を減らす
    // ==============================

    public void UsePaymentGameCount()
    {
        Debug.Log(
            $"[ターン消費前] Remaining = {RemainingPaymentGameCount}"
        );

        RemainingPaymentGameCount--;

        if (RemainingPaymentGameCount < 0)
        {
            RemainingPaymentGameCount = 0;
        }

        Debug.Log(
            $"[ターン消費後] Remaining = {RemainingPaymentGameCount}"
        );
    }


    // ==============================
    // ステージクリア
    // ==============================

    public void NextPaymentStage()
    {
        PaymentStage++;

        TargetCoin =
            Mathf.RoundToInt(
                TargetCoin * targetMultiplier
            );

        PaidCoin = 0;

        PaymentAmount = 0;

        RemainingPaymentGameCount +=
            maxPaymentGameCount;

        Debug.Log(
            "次のステージへ！ " +
            "Stage=" + PaymentStage +
            " Target=" + TargetCoin
        );
    }


    // ==============================
    // 納金モード終了
    // ==============================

    public void EndPaymentMode()
    {
        IsPaymentMode = false;

        PaymentStage = 1;

        TargetCoin = 100;

        PaidCoin = 0;

        PaymentAmount = 0;

        RemainingPaymentGameCount =
            maxPaymentGameCount;
    }


    // ==============================
    // データリセット
    // ==============================

    public void ResetData()
    {
        Coin = 100;

        Bet = 1;

        ExchangeCount = 1;

        IsPaymentMode = false;

        PaymentStage = 1;

        TargetCoin = 100;

        PaidCoin = 0;

        PaymentAmount = 0;

        RemainingPaymentGameCount =
            maxPaymentGameCount;
    }
}