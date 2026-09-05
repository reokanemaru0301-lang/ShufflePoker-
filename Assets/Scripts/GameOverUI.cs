using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverUI
    : MonoBehaviour
{
    [SerializeField]
    private TMP_Text scoreText;
    public void ReturnTitle()
    {
        PokerGameManager manager =
                PokerGameManager.Instance;
        PokerGameManager.Instance
                   .ResetData();
        manager.IsPaymentMode = true;
        SceneManager.LoadScene(
            "New Title"
        );
    }
    private void Start()
    {
        PokerGameManager manager =
            PokerGameManager.Instance;

        // 累計獲得コイン
        int totalWinCoin =
            manager.TotalWinCoin;

        // 倍率
        float multiplier =
            manager.TargetMultiplier;

        // スコア計算
        int score =
            Mathf.RoundToInt(
                totalWinCoin * multiplier
            );

        // 表示
        scoreText.text =
            $"累計獲得コイン：{totalWinCoin}\n" +
            $"倍率：×{multiplier:0.0}\n" +
            $"────────────\n" +
            $"スコア：{score}";
    }
}