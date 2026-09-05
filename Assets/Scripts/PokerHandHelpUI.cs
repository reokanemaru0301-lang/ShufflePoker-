using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class PokerHandHelpUI : MonoBehaviour
{
    [SerializeField] private GameObject pokerHandPanel;

    private void Start()
    {
        // ゲーム開始時は役確認パネルを非表示
        pokerHandPanel.SetActive(false);
        PokerGameManager.Instance.StartPaymentMode();
    }

    public void OpenPokerHandHelp()
    {
        pokerHandPanel.SetActive(true);
    }

    public void ClosePokerHandHelp()
    {
        pokerHandPanel.SetActive(false);
    }
}