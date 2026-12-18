using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerSO", menuName = "Game Data/Player/Player", order = 1)]
public class PlayerSO : ScriptableObject
{
    public string playerName;
    public Sprite playerImage;
    public float health;
    public float speed;
    public WeaponSO startingWeapon;
}
