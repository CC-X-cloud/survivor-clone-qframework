using QFramework;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace WebProject
{
    public partial class PlayerController : ViewController
    {
        [Min(1f)] public float ExAddMagnification = 1.2f;

        InputAction moveAction;
        Rigidbody2D rb2D;
        PlayerModel playerModel;
        EquipmentSystem equipmentSystem;
        Vector2 moveDir;
        SpriteRenderer spriteRenderer;
        Color normalColor;
        Coroutine hurtFlash;
        bool isDead;
        bool choosingReward;

        void Start()
        {
            // CORE-LOOP: connect the scene components and use the selected character's stats.
            playerModel = this.GetModel<PlayerModel>();
            equipmentSystem = this.GetSystem<EquipmentSystem>();
            rb2D = GetComponent<Rigidbody2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            normalColor = spriteRenderer.color;
            if (playerModel.PlayerIco != null) spriteRenderer.sprite = playerModel.PlayerIco;

            moveAction = GetComponent<PlayerInput>().actions["Move"];
            moveAction.performed += OnMoveInput;
            moveAction.canceled += OnMoveCanceled;
        }

        void FixedUpdate()
        {
            rb2D.velocity = moveDir * playerModel.speed;
            if (moveDir.x == 0f) return;

            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x) * Mathf.Sign(moveDir.x);
            transform.localScale = scale;
        }

        void OnMoveInput(InputAction.CallbackContext context)
        {
            moveDir = context.ReadValue<Vector2>();
        }

        void OnMoveCanceled(InputAction.CallbackContext context)
        {
            moveDir = Vector2.zero;
        }

        public void Injured(float damage)
        {
            if (isDead || Time.timeScale <= 0f || damage <= 0f) return;

            playerModel.health = Mathf.Max(0f, playerModel.health - damage);
            if (hurtFlash != null) StopCoroutine(hurtFlash);
            hurtFlash = StartCoroutine(FlashOnHit());
            if (playerModel.health <= 0f) Death();
        }

        public void Death()
        {
            // CORE-LOOP: zero HP ends the run exactly once.
            if (isDead) return;
            isDead = true;
            rb2D.velocity = Vector2.zero;
            Time.timeScale = 0f;
            UIKit.OpenPanel<DaethPanel>();
        }

        void OnTriggerEnter2D(Collider2D other) => TryCollectExperience(other);

        // CORE-LOOP: retry pickups that began overlapping during the same physics step as a pause.
        void OnTriggerStay2D(Collider2D other) => TryCollectExperience(other);

        void TryCollectExperience(Collider2D other)
        {
            if (isDead || choosingReward || Time.timeScale <= 0f) return;
            if (!other.TryGetComponent(out ExperiencePoints experience) || !experience.TryCollect()) return;

            this.SendCommand(new ExAdd(experience.experiencePonts));
            TryOfferLevelReward();
        }

        bool TryOfferLevelReward()
        {
            // CORE-LOOP: apply overflow one level at a time; never pause for an empty reward pool.
            while (playerModel.experience >= playerModel.nxtlevelnedd)
            {
                float nextThreshold = playerModel.nxtlevelnedd * Mathf.Max(1f, ExAddMagnification);
                this.SendCommand(new LevelAdd(nextThreshold));
                var choices = equipmentSystem.DrawWeaponRewards(3);
                if (choices.Count == 0) continue;

                choosingReward = true;
                Time.timeScale = 0f;
                UIKit.OpenPanel<RewardsPanel>(new RewardsPanelData(choices, CompleteLevelReward));
                return true;
            }
            return false;
        }

        void CompleteLevelReward(WeaponSO weapon)
        {
            if (!choosingReward || isDead) return;
            equipmentSystem.AddWeaponData(weapon);
            choosingReward = false;
            if (!TryOfferLevelReward()) Time.timeScale = 1f;
        }

        IEnumerator FlashOnHit()
        {
            spriteRenderer.color = Color.red;
            yield return new WaitForSecondsRealtime(0.1f);
            spriteRenderer.color = normalColor;
            hurtFlash = null;
        }

        void OnDestroy()
        {
            if (moveAction == null) return;
            moveAction.performed -= OnMoveInput;
            moveAction.canceled -= OnMoveCanceled;
        }
    }
}
