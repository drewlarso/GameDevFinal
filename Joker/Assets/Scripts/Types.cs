using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public enum SortType
{
    Rank,
    Suit
}

public enum HandType
{
    RoyalFlush,
    StraightFlush,
    FourOfAKind,
    FullHouse,
    Flush,
    Straight,
    ThreeOfAKind,
    TwoPair,
    Pair,
    HighCard,
    None
}

public abstract class TurnController : MonoBehaviour
{
    public Combatant combatant;
    public UnityEvent OnTurnCompleted;
    public abstract IEnumerator StartTurn();
}

public enum PlayerTurnState
{
    Start,
    SelectingHand,
    SelectingTargets,
    PlayOut
}
