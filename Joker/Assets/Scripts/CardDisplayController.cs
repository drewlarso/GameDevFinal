using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class CardDisplayController : MonoBehaviour
{
    public HandManager handManager;
    public PlayerTurnController playerTurnController;
    public RectTransform cardImagePrefab;
    public TMP_Text handTypeText;

    public Button sortByRankButton;
    public Button sortBySuitButton;
    public Button discardButton;
    public Button submitButton;
    public Button backButton;

    public float spacing = 20f;
    public float fanAngle = 10f;
    public float fanDepth = 5f;
    public float selectedHeight = 100f;
    public float lerpSpeed = 10f;
    public float spread = 1f;

    public UnityEvent<Card> CardClicked;
    public UnityEvent SortByRankButtonClicked;
    public UnityEvent SortBySuitButtonClicked;
    public UnityEvent DiscardButtonClicked;
    public UnityEvent SubmitButtonClicked;
    public UnityEvent BackButtonClicked;

    private readonly Dictionary<Card, RectTransform> cardVisuals = new();

    private RectTransform rectTransform;

    private void Start()
    {
        rectTransform = GetComponent<RectTransform>();

        sortByRankButton.onClick.AddListener(() => SortByRankButtonClicked.Invoke());
        sortBySuitButton.onClick.AddListener(() => SortBySuitButtonClicked.Invoke());
        discardButton.onClick.AddListener(() => DiscardButtonClicked.Invoke());
        submitButton.onClick.AddListener(() => SubmitButtonClicked.Invoke());
        backButton.onClick.AddListener(() => BackButtonClicked.Invoke());

        backButton.gameObject.SetActive(false);

        PositionCards();
        StartCoroutine(Hide());
    }

    private void Update()
    {
        UpdateButtons();
        SyncHand();
        PositionCards();
        UpdateText();
    }

    public IEnumerator Show()
    {
        Vector2 targetPosition = new Vector2(0, 350);
        Vector2 targetScale = new Vector3(1f, 1f, 1f);
        spread = 1.25f;

        yield return StartCoroutine(MoveRectTo(targetPosition, targetScale));
    }

    public IEnumerator Hide()
    {
        Vector2 targetPosition = new Vector2(0, 200);
        Vector2 targetScale = new Vector3(0.75f, 0.75f, 0.75f);
        spread = 0.75f;

        yield return StartCoroutine(MoveRectTo(targetPosition, targetScale));
    }

    public IEnumerator MoveRectTo(Vector2 targetPosition, Vector2 targetScale)
    {
        while (Vector2.Distance(rectTransform.anchoredPosition, targetPosition) > 0.01f)
        {
            rectTransform.anchoredPosition = Vector2.Lerp(
                rectTransform.anchoredPosition,
                targetPosition,
                Time.deltaTime * lerpSpeed
            );
            rectTransform.localScale = Vector3.Lerp(
                rectTransform.localScale,
                targetScale,
                Time.deltaTime * lerpSpeed
            );
            yield return null;
        }

        rectTransform.anchoredPosition = targetPosition;
        rectTransform.localScale = targetScale;
    }

    private RectTransform CreateCard(Card card)
    {
        RectTransform newCard = Instantiate(cardImagePrefab, transform);
        Image newCardSprite = newCard.GetComponent<Image>();
        newCardSprite.sprite = Resources.Load<Sprite>(card.ToString());
        Button newCardButton = newCard.GetComponent<Button>();
        newCardButton.onClick.AddListener(() => CardClicked.Invoke(card));
        cardVisuals.Add(card, newCard);
        return newCard;
    }

    private void UpdateButtons()
    {
        foreach (RectTransform rect in cardVisuals.Values)
        {
            Button button = rect.GetComponent<Button>();
            if (button != null)
                button.interactable =
                    playerTurnController.TurnState == PlayerTurnState.SelectingHand;
        }
        discardButton.interactable = playerTurnController.CanDiscard;
        submitButton.interactable = playerTurnController.CanSubmit;
    }

    private void SyncHand()
    {
        List<Card> hand = handManager.GetHand();
        List<Card> cardsToRemove = new();

        foreach (Card card in cardVisuals.Keys)
        {
            if (!hand.Contains(card))
                cardsToRemove.Add(card);
        }

        foreach (Card card in cardsToRemove)
        {
            Destroy(cardVisuals[card].gameObject);
            cardVisuals.Remove(card);
        }

        foreach (Card card in hand)
        {
            if (!cardVisuals.ContainsKey(card))
                CreateCard(card);
        }
    }

    private void PositionCards()
    {
        List<Card> hand = handManager.GetHand();

        for (int i = 0; i < hand.Count; i++)
        {
            Card card = hand[i];
            if (!cardVisuals.ContainsKey(card))
                continue;
            RectTransform cardRect = cardVisuals[card];

            float center = (cardVisuals.Count - 1) / 2f;
            float offset = i - center;
            bool selected = handManager.GetSelected().Contains(card);

            Vector3 targetPosition = new Vector3(
                offset * spacing,
                -offset * offset * fanDepth / (cardVisuals.Count / 5f)
            );
            targetPosition.y += selected ? selectedHeight * spread : 0;
            targetPosition *= new Vector2(spread, spread);
            Quaternion targetRotation = Quaternion.Euler(
                0,
                0,
                -offset * fanAngle / (cardVisuals.Count / 5f) * spread
            );

            cardRect.localPosition = Vector3.Lerp(
                cardRect.localPosition,
                targetPosition,
                Time.deltaTime * lerpSpeed
            );
            cardRect.localRotation = Quaternion.Lerp(
                cardRect.localRotation,
                targetRotation,
                Time.deltaTime * lerpSpeed
            );

            cardRect.SetAsLastSibling();
        }
    }

    private void UpdateText()
    {
        HandType type = handManager.GetHandType();
        if (type == HandType.None)
            handTypeText.text = "";
        else
            handTypeText.text = System
                .Text.RegularExpressions.Regex.Replace(
                    type.ToString(),
                    "(?<=[a-z])(?=[A-Z])|(?<=[0-9])(?=[A-Z])",
                    " "
                )
                .Replace("AKind", "A Kind");
    }
}
