using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerConfigSO", menuName = "Game Data/Player/Player Config", order = 1)]
public class PlayerConfigSO : ScriptableObject
{
    public List<PlayerSO> playerConfigs = new List<PlayerSO>();
}
