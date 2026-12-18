using UnityEngine;
using QFramework;

// 1.请在菜单 编辑器扩展/Namespace Settings 里设置命名空间
// 2.命名空间更改后，生成代码之后，需要把逻辑代码文件（非 Designer）的命名空间手动更改
namespace WebProject
{
	public partial class Enemy : ViewController
	{
		public Transform target;
		public GameObject Experience;
		Rigidbody2D rb;
		private float health = 100; // Example health value
        void Start()
		{
			rb = GetComponent<Rigidbody2D>();
		}

        private void FixedUpdate()
        {
            if (target == null)
			{
				return;
			}
			Vector3 direction = (target.position - transform.position).normalized;
			float speed = 2f; // Adjust the speed as needed
			rb.velocity = direction * speed;
        
        }
        public void Init(Transform player,EnemySO data)
		{
			target = player;
			this.health = data.health;
		}
		public void TakeDamage(int damage)
		{
			if(health <= 0)
			{
				Destroy(gameObject);
				GameObject.Instantiate(Experience, transform.position, Quaternion.identity);
                return;
            }
            health -= damage;
			
        }
	}
}
