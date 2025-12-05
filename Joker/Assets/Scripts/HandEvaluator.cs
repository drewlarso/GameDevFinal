using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class HandEvaluator : MonoBehaviour
{
    public static HandType Evaluate(List<Card> cards)
    {
        if (cards.Count == 0)
            return HandType.None;

        bool isFlush = EvaluateFlush(cards);
        bool isStraight = EvaluateStraight(cards);
        List<int> rankCounts = GetRankCounts(cards);

        if (EvaluateRoyalFlush(cards))
            return HandType.RoyalFlush;
        if (isStraight && isFlush)
            return HandType.StraightFlush;
        if (rankCounts[0] == 4)
            return HandType.FourOfAKind;
        if (rankCounts.Count >= 2 && rankCounts[0] == 3 && rankCounts[1] == 2)
            return HandType.FullHouse;
        if (isFlush)
            return HandType.Flush;
        if (isStraight)
            return HandType.Straight;
        if (rankCounts[0] == 3)
            return HandType.ThreeOfAKind;
        if (rankCounts.Count >= 2 && rankCounts[0] == 2 && rankCounts[1] == 2)
            return HandType.TwoPair;
        if (rankCounts[0] == 2)
            return HandType.Pair;

        return HandType.HighCard;
    }

    private static bool EvaluateFlush(List<Card> cards)
    {
        if (cards.Count < 5)
            return false;

        return cards.All(c => c.Suit == cards[0].Suit);
    }

    private static bool EvaluateStraight(List<Card> cards)
    {
        if (cards.Count < 5)
            return false;

        List<int> ranks = cards.Select(c => c.Rank).OrderBy(c => c).ToList();

        if (ranks.SequenceEqual(new[] { 1, 10, 11, 12, 13 }))
            return true;

        for (int i = 1; i < cards.Count; i++)
        {
            if (ranks[i] != ranks[i - 1] + 1)
                return false;
        }

        return true;
    }

    private static bool EvaluateRoyalFlush(List<Card> cards)
    {
        if (!EvaluateFlush(cards))
            return false;

        List<int> ranks = cards.Select(c => c.Rank).OrderBy(c => c).ToList();
        if (!ranks.SequenceEqual(new[] { 1, 10, 11, 12, 13 }))
            return false;

        return true;
    }

    private static List<int> GetRankCounts(List<Card> cards)
    {
        return cards.GroupBy(c => c.Rank).Select(g => g.Count()).OrderByDescending(c => c).ToList();
    }
}
