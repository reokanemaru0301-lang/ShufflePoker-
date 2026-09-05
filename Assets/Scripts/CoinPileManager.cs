using UnityEngine;

public class CoinPileManager : MonoBehaviour
{
    [Header("コインPrefab")]
    [SerializeField]
    private GameObject coinPrefab;

    [Header("コインを置く親")]
    [SerializeField]
    private Transform coinParent;

    [Header("100コインごとに1枚")]
    [SerializeField]
    private int coinPerObject = 100;

    [Header("配置範囲")]
    [SerializeField]
    private float minX = -5f;

    [SerializeField]
    private float maxX = 5f;

    [SerializeField]
    private float minY = -3f;

    [SerializeField]
    private float maxY = 3f;


    private int currentCoinObjectCount;


    private void Start()
    {
        PokerGameManager manager =
            PokerGameManager.Instance;

        currentCoinObjectCount =
            manager.TotalWinCoin / coinPerObject;

        manager.OnTotalWinCoinChanged +=
            OnTotalWinCoinChanged;

        CreateInitialCoins();
    }


    private void OnDestroy()
    {
        if (PokerGameManager.Instance != null)
        {
            PokerGameManager.Instance
                .OnTotalWinCoinChanged -=
                OnTotalWinCoinChanged;
        }
    }


    // ==============================
    // 最初のコイン生成
    // ==============================

    private void CreateInitialCoins()
    {
        for (int i = 0; i < currentCoinObjectCount; i++)
        {
            CreateCoinObject();
        }
    }


    // ==============================
    // 累計コイン変更
    // ==============================

    private void OnTotalWinCoinChanged(
        int totalWinCoin
    )
    {
        int targetCount =
            totalWinCoin / coinPerObject;

        while (
            currentCoinObjectCount <
            targetCount
        )
        {
            CreateCoinObject();

            currentCoinObjectCount++;
        }
    }


    // ==============================
    // コイン生成
    // ==============================

    private void CreateCoinObject()
    {
        Vector3 position =
            new Vector3(
                Random.Range(minX, maxX),
                Random.Range(minY, maxY),
                0f
            );

        Instantiate(
            coinPrefab,
            position,
            Quaternion.identity,
            coinParent
        );
    }
}