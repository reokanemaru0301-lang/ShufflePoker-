using System.Collections.Generic;
using UnityEngine;

public class PayoutTable : MonoBehaviour
{
    public static readonly Dictionary<Pokeryaku.PokerHand, int>
        Payouts =
        new Dictionary<Pokeryaku.PokerHand, int>()
        {
            { Pokeryaku.PokerHand.HighCard, 0 },
            { Pokeryaku.PokerHand.OnePair, 1 },
            { Pokeryaku.PokerHand.TwoPair, 2 },
            { Pokeryaku.PokerHand.ThreeOfAKind, 5 },
            { Pokeryaku.PokerHand.Straight, 10 },
            { Pokeryaku.PokerHand.Flush, 20 },
            { Pokeryaku.PokerHand.FullHouse, 50 },
            { Pokeryaku.PokerHand.FourOfAKind, 100 },
            { Pokeryaku.PokerHand.StraightFlush, 250 },
            { Pokeryaku.PokerHand.RoyalFlush, 500 }
        };
}