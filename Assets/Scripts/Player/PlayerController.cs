using QFramework;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
using UnityEngine.InputSystem;

namespace WebProject
{
    public partial class PlayerController : ViewController
    {
        public float ExAddMagnification = 1.2f;


        PlayerInput playerInput;
        Rigidbody2D rb2D;
        PlayerModel playerModel;
        Vector2 moveDir;


        void Start()
        {
            playerModel = this.GetModel<PlayerModel>();
            playerInput = GetComponent<PlayerInput>();
            rb2D = GetComponent<Rigidbody2D>();
            playerInput.actions["Move"].performed += OnMoveInput;
            playerInput.actions["Move"].canceled += OnMoveCanceled;
            
        }

        private void FixedUpdate()
        {
            Move();
        }
        #region 移动脚本
        void Move()
        {
            rb2D.velocity = moveDir * 5f;
            //处理反转
            if (moveDir.x > 0)
            {
                transform.localScale = new Vector3(1, 1,1);
            }
            else if (moveDir.x < 0)
            {
                transform.localScale = new Vector3(-1, 1,1);
            }
        }
        void OnMoveInput(InputAction.CallbackContext context)
        {
            moveDir = context.ReadValue<Vector2>();
        }
        void OnMoveCanceled(InputAction.CallbackContext context)
        {
            moveDir = Vector2.zero;
        }
        #endregion

        public void Injured()
        {

        }
        public void Death()
        {

        }

        //这里处理经验吸收和等级提升检测。
        private void OnTriggerEnter2D(Collider2D other)
        {
            ExperiencePoints ex = other.GetComponent<ExperiencePoints>();
            if (ex != null)
            {
                if (playerModel.nxtlevelnedd <= playerModel.experience)
                {
                    //这里经验系统负责计算。
                    Time.timeScale = 0;
                    float nextNedd = playerModel.nxtlevelnedd * ExAddMagnification;
                    //这里要改 12/2 没做完，其实现在也可以不做溢出继承了
                    this.SendCommand(new LevelAdd(nextNedd));
                    Debug.Log($"玩家升级，当前等级{playerModel.level}，当前经验{playerModel.experience}，下一级所需经验{playerModel.nxtlevelnedd}");
                    UIKit.OpenPanel<RewardsPanel>();
                }
                else
                {
                    this.SendCommand(new ExAdd(ex.experiencePonts));
                    Destroy(other.gameObject);
                }   

                Debug.Log($"玩家经验" + playerModel.experience);
            }
        }
        private void OnDestroy()
        {
            playerInput.actions["Move"].performed -= OnMoveInput;
            playerInput.actions["Move"].canceled -= OnMoveCanceled;
        }
    }
}
