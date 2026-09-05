using System.Collections.Generic;
using System.Linq;
using static Pokeryaku;

public static class HandEvaluator
{
    public static PokerHand Evaluate(List<Card> hand)
    {
        // 数字順に並べる
        var ordered =
            hand
            .OrderBy(card => (int)card.Rank)
            .ToList();

        // 同じ数字の枚数を数える
        var groups =
            hand
            .GroupBy(card => card.Rank)
            .Select(group => group.Count())
            .OrderByDescending(count => count)
            .ToList();

        // Flush判定
        bool isFlush =
            hand.All(card =>
                card.Suit == hand[0].Suit);

        // Straight判定
        bool isStraight = true;

        for (int i = 0; i < ordered.Count - 1; i++)
        {
            int current =
                (int)ordered[i].Rank;

            int next =
                (int)ordered[i + 1].Rank;

            if (next != current + 1)
            {
                isStraight = false;
                break;
            }
        }

        // A2345対応
        bool isWheelStraight =
            ordered[0].Rank == Rank.Two &&
            ordered[1].Rank == Rank.Three &&
            ordered[2].Rank == Rank.Four &&
            ordered[3].Rank == Rank.Five &&
            ordered[4].Rank == Rank.Ace;

        if (isWheelStraight)
        {
            isStraight = true;
        }

        // Royal Flush
        if (
            isStraight &&
            isFlush &&
            ordered[0].Rank == Rank.Ten &&
            ordered[4].Rank == Rank.Ace
        )
        {
            return PokerHand.RoyalFlush;
        }

        // Straight Flush
        if (
            isStraight &&
            isFlush
        )
        {
            return PokerHand.StraightFlush;
        }

        // Four of a Kind
        if (groups[0] == 4)
        {
            return PokerHand.FourOfAKind;
        }

        // Full House
        if (
            groups.Count >= 2 &&
            groups[0] == 3 &&
            groups[1] == 2
        )
        {
            return PokerHand.FullHouse;
        }

        // Flush
        if (isFlush)
        {
            return PokerHand.Flush;
        }

        // Straight
        if (isStraight)
        {
            return PokerHand.Straight;
        }

        // Three of a Kind
        if (groups[0] == 3)
        {
            return PokerHand.ThreeOfAKind;
        }

        // Two Pair
        if (
            groups.Count >= 2 &&
            groups[0] == 2 &&
            groups[1] == 2
        )
        {
            return PokerHand.TwoPair;
        }

        // One Pair
        if (groups[0] == 2)
        {
            return PokerHand.OnePair;
        }

        // High Card
        return PokerHand.HighCard;
    }
}