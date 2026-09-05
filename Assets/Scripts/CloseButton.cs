using UnityEngine;

public class CloseButton : MonoBehaviour
{
    [SerializeField] private GameObject pokerHandPanel;
    public void ClosePanel()
    {
        pokerHandPanel.SetActive(false);
    }
}
