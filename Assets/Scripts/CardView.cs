using UnityEngine;
using UnityEngine.UI;

public class CardView : MonoBehaviour
{
    [SerializeField] private Image image;

    private bool selected = false;

    public bool Selected => selected;

    private Card currentCard;

    public void SetCard(Card card, Sprite sprite)
    {
        currentCard = card;
        image.sprite = sprite;
    }

    public void SetSprite(Sprite sprite)
    {
        image.sprite = sprite;
    }

    public Card GetCard()
    {
        return currentCard;
    }

    public Sprite GetSprite()
    {
        return image.sprite;
    }

    public void Select()
    {
        selected = !selected;

        if (selected)
        {
            transform.localPosition += Vector3.up * 30;
        }
        else
        {
            transform.localPosition -= Vector3.up * 30;
        }
    }

    public void Deselect()
    {
        if (selected)
        {
            selected = false;
            transform.localPosition -= Vector3.up * 30;
        }
    }
}