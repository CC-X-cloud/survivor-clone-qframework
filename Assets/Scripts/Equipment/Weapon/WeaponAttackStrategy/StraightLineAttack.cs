using QFramework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using WebProject;

[CreateAssetMenu(fileName = "StraightLineAttack", menuName = "Game Data/Equipment/Weapon/Attack Strategy/Straight Line Attack")]
public class StraightLineAttack : AttackStrategyBase
{
    
    public Vector2 offset = new Vector2(3f, 0f);
    public Vector2 scope = new Vector2(5f, 5f);
    public override void Execute(Transform player)
    {
        Vector2 center = player.transform.position;
        if (player.transform.localScale.x < 0)
        {
            offset.x = -Mathf.Abs(offset.x);
        }
        else
        {
            offset.x = Mathf.Abs(offset.x);
        }
        Collider2D[] hitColliders = Physics2D.OverlapBoxAll(center + offset, scope, player.transform.eulerAngles.z);
        foreach (var hitCollider in hitColliders)
        {
            Enemy enemy = hitCollider.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(100);
            }
            else
            {
                Debug.Log("No enemy found in the attack range.");
            }
        }
    }
}
