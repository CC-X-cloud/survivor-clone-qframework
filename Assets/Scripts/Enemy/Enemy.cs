using QFramework;
using UnityEngine;
using UnityEngine.Pool;

namespace WebProject
{
    public partial class Enemy : ViewController
    {
        public Transform target;
        public GameObject Experience;

        Rigidbody2D rb;
        IObjectPool<GameObject> ownerPool;
        EnemySO data;
        SpriteRenderer spriteRenderer;
        float health;
        float nextAttackTime;
        bool alive;

        public void Init(Transform player, EnemySO config, IObjectPool<GameObject> pool)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            target = player;
            data = config;
            ownerPool = pool;
            if(spriteRenderer != null) spriteRenderer.sprite = config.image;
            rb = GetComponent<Rigidbody2D>();
        }

        public void PrepareForSpawn(Vector3 position)
        {
            // CORE-LOOP: a pooled enemy starts with fresh life, motion and attack timing.
            health = data.health;
            alive = true;
            transform.position = position;
            rb.position = position;
            rb.velocity = Vector2.zero;
            rb.angularVelocity = 0f;
            nextAttackTime = Time.time + Mathf.Max(0.01f, data.attackInterval);
        }

        void FixedUpdate()
        {
            if (!alive || target == null) return;
            Vector2 direction = ((Vector2)(target.position - transform.position)).normalized;
            rb.velocity = direction * 2f;
        }

        void Update()
        {
            // CORE-LOOP: enemy attacks honor pause and the configured interval.
            if (!alive || target == null || Time.timeScale <= 0f || data.enemyAttackWay == null) return;
            if (Time.time < nextAttackTime) return;

            nextAttackTime = Time.time + Mathf.Max(0.01f, data.attackInterval);
            data.enemyAttackWay.Execute(transform, data.attackDamage);
        }

        public void TakeDamage(float damage)
        {
            if (!alive || damage <= 0f) return;
            health -= damage;
            if (health > 0f) return;

            alive = false;
            Vector3 dropPosition = transform.position;
            ownerPool.Release(gameObject);
            Instantiate(Experience, dropPosition, Quaternion.identity);
        }
    }
}
