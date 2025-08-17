using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public PlayerInputControl inputControl;
    public Vector2 inputDirection;
    public Rigidbody2D rb;
    public PhysicsCheck physicsCheck;
    public PlayerAnimation playerAnimation;
    public PlayerCharacter character;

    [Header("基本参数")]
    public float speed = 200;
    public float runSpeed = 200;
    public float walkSpeed = 100;
    public float jumpForce = 16.5f;
    public bool isHurt;
    public float hurtForce;
    public bool isDead = false;
    public bool isAttack=false;
    //public bool CanAttack;

    //public int combo=0;
    [Header("物理材质")]
    public PhysicsMaterial2D normal;
    public PhysicsMaterial2D wall;
    private void Awake()
    {
        inputControl = new PlayerInputControl();
        rb = GetComponent<Rigidbody2D>();
        inputControl.Gameplay.Jump.started += Jump;
        physicsCheck = GetComponent<PhysicsCheck>();
        playerAnimation = GetComponent<PlayerAnimation>();
        character=GetComponent<PlayerCharacter>();
        //攻击
        inputControl.Gameplay.Attack.started += PlayerAttack;
    }
    private void OnEnable()
    {
        inputControl.Enable();
    }
    private void OnDisable()
    {
        inputControl.Disable();
    }
    private void Update()
    {
        inputDirection = inputControl.Gameplay.Move.ReadValue<Vector2>();
    }
    private void FixedUpdate()
    {
        rb.sharedMaterial = physicsCheck.isGround ? normal : wall;
        if (!isHurt && !isAttack) 
            Move();
        //跳跃时切换没有摩擦力的状态，防止粘墙上
        
        //= physicsCheck.isGround?normal:Wall;

    }
    public void Move()
    {
        if (inputControl.Gameplay.ControlSpeed.IsPressed())
            speed = walkSpeed;
        else
            speed = runSpeed;

        rb.velocity = new Vector2( inputDirection.x * speed*Time.deltaTime,rb.velocity.y);
        //翻转
        //      combo = combo >= 3 ? 0 : combo;
        int faceDir = (int)transform.position.x;
        if (inputDirection.x == 0)
        {
            faceDir = transform.localScale.x>0?1:-1;
        }
        else if (inputDirection.x > 0)
            faceDir = 1;
        else if (inputDirection.x < 0)
            faceDir = -1;
        transform.localScale = new Vector3(faceDir*Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);//Mathf.Abs
    }
    private void Jump(InputAction.CallbackContext context)
    {
        if(physicsCheck.isGround&&character.ChangePower(-20))
        rb.AddForce(transform.up * jumpForce, ForceMode2D.Impulse);
    }
    public void GetHurt(Transform attacker)
    {
        isHurt = true;
        rb.velocity = Vector2.zero;
        Vector2 dir = new Vector2(transform.position.x - attacker.position.x, 0).normalized;
        rb.AddForce (dir*hurtForce, ForceMode2D.Impulse);
    }
    public void PlayerDead()
    {
        isDead = true;
        inputControl.Gameplay.Disable();
    }
    private void PlayerAttack(InputAction.CallbackContext context)
    {
        if(character.ChangePower(-20))
{        playerAnimation.PlayerAttack();
            isAttack = true;
        }
  //      combo++;
  //      combo = combo >= 3 ? 0 : combo;
    }
}
