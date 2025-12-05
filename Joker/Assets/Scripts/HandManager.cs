using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class HandManager : MonoBehaviour
{
    public DeckManager deckManager;
    public CardDisplayController cardDisplayController;
    public AudioSource drawSound;

    private List<Card> hand = new();
    private List<Card> selected = new();

    public List<Card> GetHand() => hand;

    public List<Card> GetSelected() => selected;

    public List<Card> ClearSelected() => selected = new();

    public HandType GetHandType() => HandEvaluator.Evaluate(selected);

    private void Start()
    {
        cardDisplayController.CardClicked.AddListener(Select);
        cardDisplayController.SortByRankButtonClicked.AddListener(() => SortHand(SortType.Rank));
        cardDisplayController.SortBySuitButtonClicked.AddListener(() => SortHand(SortType.Suit));
    }

    public void SortHand(SortType type)
    {
        hand = type switch
        {
            SortType.Rank => hand.OrderBy(c => c.Rank).ToList(),
            SortType.Suit => hand.OrderBy(c => c.Suit).ToList(),
            _ => hand,
        };
    }

    public void Discard()
    {
        foreach (Card card in selected)
            hand.Remove(card);

        selected.Clear();
    }

    public void Draw()
    {
        hand.Add(deckManager.Draw());
    }

    public IEnumerator DelayedDraw(float delay)
    {
        yield return new WaitForSeconds(delay);
        drawSound.Play();
        hand.Add(deckManager.Draw());
    }

    private void Select(Card card)
    {
        if (!hand.Contains(card))
            return;

        if (selected.Contains(card))
        {
            selected.Remove(card);
        }
        else
        {
            if (selected.Count >= 5)
                return;
            selected.Add(card);
        }
    }
}
