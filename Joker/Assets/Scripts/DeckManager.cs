using System.Collections.Generic;
using UnityEngine;

public class DeckManager : MonoBehaviour
{
    private readonly List<Card> cards = new();

    private void Start()
    {
        Reshuffle();
    }

    private void Reshuffle()
    {
        cards.Clear();

        string[] suits = { "Diamonds", "Spades", "Clubs", "Hearts" };

        foreach (string suit in suits)
        {
            for (int rank = 1; rank <= 13; rank++)
            {
                cards.Add(new(rank, suit));
            }
        }

        Shuffle();
    }

    private void Shuffle()
    {
        for (int i = cards.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i - 1);
            (cards[i], cards[j]) = (cards[j], cards[i]);
        }
    }

    public Card Draw()
    {
        if (cards.Count == 0)
            Reshuffle();

        Card card = cards[^1];
        cards.Remove(card);

        return card;
    }
}
