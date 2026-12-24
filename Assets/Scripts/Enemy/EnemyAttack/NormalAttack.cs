using UnityEngine;
using WebProject;

[CreateAssetMenu(fileName = "NormalAttack", menuName = "Game Data/Enemy/Attack Strategy/Normal Attack")]
public class NormalAttack : AttackStrategyBase
{
    public Vector2 size = new Vector2(2f, 2f);

    public override void Execute(Transform attacker, float damage)
    {
        // CORE-LOOP: a physics query takes a layer mask, and a miss is normal.
        Collider2D hit = Physics2D.OverlapBox(attacker.position, size, attacker.eulerAngles.z, LayerMask.GetMask("Player"));
        if (hit != null && hit.GetComponentInParent<PlayerController>() is PlayerController player)
            player.Injured(damage);
    }
}
