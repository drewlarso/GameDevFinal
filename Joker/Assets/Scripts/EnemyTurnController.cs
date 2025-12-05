using System.Collections;
using UnityEngine;

public class EnemyTurnController : TurnController
{
    public Combatant player;

    public override IEnumerator StartTurn()
    {
        if (!combatant.isDead)
        {
            CameraController.Instance.SetPosition(
                CameraController.Instance.CenterPivot,
                CameraController.Instance.EnemyCenterLookAt,
                new(-1, 0, transform.position.z),
                new(0, 0, transform.position.z)
            );

            yield return new WaitForSeconds(1);
            combatant.animator.SetTrigger("Attack");
            yield return new WaitForSeconds(1);

            CameraController.Instance.SetPosition(
                CameraController.Instance.CenterPivot,
                CameraController.Instance.PlayerCenterLookAt,
                new(1, 0, player.transform.position.z + 1),
                new(0, 0, player.transform.position.z + 1)
            );

            player.showHealthBar = true;
            yield return new WaitForSeconds(1);

            player.animator.SetTrigger("Hit");
            player.TakeDamage(Random.Range(10, 50));

            yield return new WaitUntil(() => player.isDead == false);

            yield return new WaitForSeconds(2);
            player.showHealthBar = false;
        }
    }
}
