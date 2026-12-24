using UnityEngine;
using WebProject;

[CreateAssetMenu(fileName = "StraightLineAttack", menuName = "Game Data/Equipment/Weapon/Attack Strategy/Straight Line Attack")]
public class StraightLineAttack : AttackStrategyBase
{
    
    public Vector2 offset = new Vector2(3f, 0f);
    public Vector2 scope = new Vector2(5f, 5f);
    public override void Execute(Transform player, float damage)
    {
        // CORE-LOOP: direction is per attack; don't mutate the shared strategy asset. 
        Vector2 attackOffset = offset;
        attackOffset.x = Mathf.Abs(attackOffset.x) * (player.localScale.x < 0f ? -1f : 1f);
        Vector2 center = (Vector2)player.position + attackOffset;
        foreach (var hit in Physics2D.OverlapBoxAll(center, scope, player.eulerAngles.z))
        {
            if (hit.TryGetComponent(out Enemy enemy)) enemy.TakeDamage(damage);
        }
    }
}
