using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerTurnController : TurnController
{
    public CardDisplayController cardDisplayController;
    public HandManager handManager;
    public SelectionManager selectionManager;
    public Combatant myCombatant;

    public bool CanDiscard { get; private set; } = true;
    public bool CanSubmit { get; private set; } = false;
    public PlayerTurnState TurnState { get; private set; } = PlayerTurnState.Start;

    private bool alreadyDiscarded = false;
    private HandType myHand = HandType.None;
    private List<Combatant> myTargets = new();
    private bool restartTurn = false;

    private void Start()
    {
        cardDisplayController.SubmitButtonClicked.AddListener(Submit);
        cardDisplayController.DiscardButtonClicked.AddListener(Discard);
        cardDisplayController.BackButtonClicked.AddListener(() => restartTurn = true);
    }

    private void Update()
    {
        if (TurnState == PlayerTurnState.SelectingHand)
        {
            CanDiscard = !alreadyDiscarded && handManager.GetSelected().Count == 1;
            CanSubmit = handManager.GetHandType() != HandType.None;
        }
        else if (TurnState == PlayerTurnState.SelectingTargets)
        {
            CanDiscard = false;
            CanSubmit = selectionManager.selected.Count == selectionManager.targetCount;
        }
        else
        {
            CanDiscard = false;
            CanSubmit = false;
        }
    }

    private void Submit()
    {
        if (TurnState == PlayerTurnState.SelectingHand)
        {
            myHand = handManager.GetHandType();
        }
        else if (TurnState == PlayerTurnState.SelectingTargets)
        {
            myTargets = selectionManager.GetCombatants();
        }
    }

    private void Discard()
    {
        if (alreadyDiscarded)
            return;
        handManager.Discard();
        alreadyDiscarded = true;
    }

    private void GoBack()
    {
        TurnState = PlayerTurnState.SelectingHand;
        myHand = HandType.None;
        myTargets.Clear();
        handManager.ClearSelected();
        restartTurn = false;
        selectionManager.canSelect = false;
        cardDisplayController.backButton.gameObject.SetActive(false);
    }

    public override IEnumerator StartTurn()
    {
        TurnState = PlayerTurnState.Start;
        myHand = HandType.None;
        myTargets.Clear();
        alreadyDiscarded = false;

        yield return StartCoroutine(StartPhase());

        while (TurnState != PlayerTurnState.PlayOut)
        {
            switch (TurnState)
            {
                case PlayerTurnState.SelectingHand:
                    yield return StartCoroutine(SelectingHandPhase());
                    break;
                case PlayerTurnState.SelectingTargets:
                    yield return StartCoroutine(SelectingTargetsPhase());
                    break;
                default:
                    TurnState = PlayerTurnState.SelectingHand;
                    break;
            }
        }

        yield return StartCoroutine(PlayOutPhase());
        yield return StartCoroutine(EndPhase());
    }

    private IEnumerator StartPhase()
    {
        handManager.ClearSelected();
        while (handManager.GetHand().Count < 10)
            yield return handManager.DelayedDraw(0.1f);
        TurnState = PlayerTurnState.SelectingHand;
        yield return null;
    }

    private IEnumerator SelectingHandPhase()
    {
        CameraController.Instance.SetPosition(
            CameraController.Instance.PlayerTurnPivot,
            CameraController.Instance.PlayerTurnLookAt
        );

        yield return StartCoroutine(cardDisplayController.Show());

        yield return new WaitUntil(() => myHand != HandType.None);

        TurnState = PlayerTurnState.SelectingTargets;
        selectionManager.targetCount = 1;
        if (myHand == HandType.Straight)
            selectionManager.targetCount = 2;
        if (myHand == HandType.Flush)
            selectionManager.targetCount = 2;
        if (myHand == HandType.StraightFlush)
            selectionManager.targetCount = 3;
        if (myHand == HandType.RoyalFlush)
            selectionManager.targetCount = 3;
        if (myHand == HandType.FullHouse)
        {
            yield return StartCoroutine(cardDisplayController.Hide());
            TurnState = PlayerTurnState.PlayOut;
        }
    }

    private IEnumerator SelectingTargetsPhase()
    {
        cardDisplayController.backButton.gameObject.SetActive(true);

        CameraController.Instance.SetPosition(
            CameraController.Instance.CenterPivot,
            CameraController.Instance.EnemyCenterLookAt,
            new(-1, 0, 0)
        );

        foreach (Combatant combatant in selectionManager.GetAllCombatants)
            combatant.showHealthBar = true;

        yield return StartCoroutine(cardDisplayController.Hide());
        selectionManager.canSelect = true;

        yield return new WaitUntil(() => myTargets.Count > 0 || restartTurn);
        cardDisplayController.backButton.gameObject.SetActive(false);
        foreach (Combatant combatant in selectionManager.GetAllCombatants)
            combatant.showHealthBar = false;
        if (restartTurn)
        {
            GoBack();
        }
        else
        {
            selectionManager.canSelect = false;
            TurnState = PlayerTurnState.PlayOut;
        }
    }

    private IEnumerator PlayOutPhase()
    {
        CameraController.Instance.SetPosition(
            CameraController.Instance.CenterPivot,
            CameraController.Instance.PlayerCenterLookAt,
            new(1, 0, transform.position.z + 1),
            new(0, 0, transform.position.z + 1)
        );

        yield return new WaitForSeconds(1);
        combatant.animator.SetTrigger("Attack");
        yield return new WaitForSeconds(1);

        // CameraController.Instance.SetPosition(
        //     CameraController.Instance.PlayerTurnPivot,
        //     CameraController.Instance.PlayerTurnLookAt
        // );

        foreach (Combatant combatant in myTargets)
            combatant.showHealthBar = true;

        myCombatant.showHealthBar = true;

        int damage = DamageCalculator.CalculateDamage(myHand);

        if (myHand == HandType.FullHouse)
        {
            myCombatant.TakeDamage(-damage);
        }
        else
        {
            CameraController.Instance.SetPosition(
                CameraController.Instance.CenterPivot,
                CameraController.Instance.EnemyCenterLookAt,
                new(-1, 0, 0)
            );

            yield return new WaitForSeconds(1);

            bool someoneDied = false;
            foreach (Combatant target in myTargets)
            {
                target.TakeDamage(damage);
                target.animator.SetTrigger("Hit");
                someoneDied = target.isDead || someoneDied;
            }
            if (someoneDied)
                yield return new WaitForSeconds(3);
        }

        yield return new WaitForSeconds(1);

        foreach (Combatant combatant in myTargets)
            combatant.showHealthBar = false;

        myCombatant.showHealthBar = false;
    }

    private IEnumerator EndPhase()
    {
        handManager.Discard();
        yield return new WaitForSeconds(1);
    }
}
