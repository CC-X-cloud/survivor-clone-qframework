using QFramework;
using UnityEngine;

public class PlayerModel : AbstractModel
{
    const float InitialLevelThreshold = 100f;

    public float health = 100f;
    public int level = 1;
    public float experience;
    public float nxtlevelnedd = InitialLevelThreshold;
    public float speed = 5f;
    public Sprite PlayerIco;

    // CORE-LOOP: the QFramework model outlives scenes, so reset it on every character selection.
    public void ResetRun(PlayerSO player)
    {
        health = player.health;
        level = 1;
        experience = 0f;
        nxtlevelnedd = InitialLevelThreshold;
        speed = player.speed;
        PlayerIco = player.playerImage;
    }

    protected override void OnInit() { }
}
