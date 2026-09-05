using System.Collections.Generic;
using UnityEngine;

public class GameManegare : MonoBehaviour
{
    [SerializeField] private CardView[] cardViews;

    private Deck deck;
    private List<Card> hand;

    void Start()
    {
        deck = new Deck();
        deck.Shuffle();

        hand = deck.Draw(5);

        UpdateCardDisplay();
    }


    void UpdateCardDisplay()
    {
        for (int i = 0; i < hand.Count; i++)
        {
            Sprite sprite = CardSpriteDatabase.Instance.GetSprite(hand[i]);
            cardViews[i].SetSprite(sprite);
        }
      
        {
            Debug.Log("UpdateCardDisplay呼ばれた");

            for (int i = 0; i < hand.Count; i++)
            {
                Sprite sprite = CardSpriteDatabase.Instance.GetSprite(hand[i]);
                cardViews[i].SetSprite(sprite);
            }
        }
    }
    
}