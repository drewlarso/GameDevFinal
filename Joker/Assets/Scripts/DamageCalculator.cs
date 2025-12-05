using UnityEngine;

public class DamageCalculator
{
    public static int CalculateDamage(HandType handType)
    {
        var (min, max) = GetDamageRange(handType);
        return Random.Range(min, max);
    }

    private static (int min, int max) GetDamageRange(HandType handType) =>
        handType switch
        {
            HandType.RoyalFlush => (195, 205),
            HandType.StraightFlush => (175, 190),
            HandType.FourOfAKind => (155, 170),
            HandType.FullHouse => (135, 150),
            HandType.Flush => (115, 130),
            HandType.Straight => (95, 110),
            HandType.ThreeOfAKind => (75, 90),
            HandType.TwoPair => (45, 60),
            HandType.Pair => (25, 40),
            HandType.HighCard => (5, 15),
            HandType.None => (0, 0),
            _ => (0, 0),
        };
}
