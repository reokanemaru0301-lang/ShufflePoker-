using UnityEngine;
using TMPro;

public class GameStart : MonoBehaviour
{
    [SerializeField]
    private GameObject targetPanel;

    [SerializeField]
    private TMP_Text targetText;

    


    public void StartGame()
    {
        PokerGameManager manager =
            PokerGameManager.Instance;

        // 納金モード開始
        manager.StartPaymentMode();

       
    }
}