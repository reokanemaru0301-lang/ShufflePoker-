using TMPro;
using UnityEngine;

public class TargetMultiplierController : MonoBehaviour
{
    [Header("倍率表示")]
    [SerializeField]
    private TMP_Text multiplierText;

    [Header("倍率設定")]
    [SerializeField]
    private float minMultiplier = 1.0f;

    [SerializeField]
    private float maxMultiplier = 5.0f;

    [SerializeField]
    private float multiplierStep = 0.5f;


    private void Start()
    {
        Refresh();
    }


    // ==============================
    // 倍率を＋
    // ==============================

    public void Plus()
    {
        PokerGameManager manager =
            PokerGameManager.Instance;

        float multiplier =
            manager.TargetMultiplier + multiplierStep;

        multiplier =
            Mathf.Clamp(
                multiplier,
                minMultiplier,
                maxMultiplier
            );

        manager.SetTargetMultiplier(multiplier);

        Refresh();
    }


    // ==============================
    // 倍率を－
    // ==============================

    public void Minus()
    {
        PokerGameManager manager =
            PokerGameManager.Instance;

        float multiplier =
            manager.TargetMultiplier - multiplierStep;

        multiplier =
            Mathf.Clamp(
                multiplier,
                minMultiplier,
                maxMultiplier
            );

        manager.SetTargetMultiplier(multiplier);

        Refresh();
    }


    // ==============================
    // UI更新
    // ==============================

    private void Refresh()
    {
        PokerGameManager manager =
            PokerGameManager.Instance;

        multiplierText.text =
            $"目標倍率：×{manager.TargetMultiplier:0.0}";
    }
}
