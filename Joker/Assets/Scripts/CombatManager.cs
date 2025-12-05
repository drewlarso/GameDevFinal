using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CombatManager : MonoBehaviour
{
    public Combatant[] combatants;

    private bool combatIsActive = true;

    private void Start()
    {
        foreach (Combatant combatant in combatants)
        {
            combatant.OnDied.AddListener(OnCombatantDied);
        }

        StartCoroutine(StartCombat());
    }

    private IEnumerator StartCombat()
    {
        CameraController.Instance.SetPosition(
            CameraController.Instance.PlayerTurnPivot,
            CameraController.Instance.PlayerTurnLookAt
        );

        yield return new WaitForSeconds(1);
        while (combatIsActive)
        {
            int enemiesAlive = 0;
            foreach (Combatant combatant in combatants)
            {
                if (!combatant.isPlayer && !combatant.isDead)
                    enemiesAlive++;
                yield return StartCoroutine(combatant.turnController.StartTurn());
            }
        }
    }

    private void OnCombatantDied(Combatant combatant)
    {
        if (combatant.isPlayer)
        {
            combatIsActive = false;
        }
    }
}
