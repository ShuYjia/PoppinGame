using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    //这张图片（以boar为例）初始（scale为1）时，图片朝左，故速度处的方向判断要*-1（左手坐标）
    [HideInInspector] protected Rigidbody2D rb;
    [HideInInspector] public Animator anim;
    [HideInInspector] public EnemyPhysicsCheck physicsCheck;
    public Transform attacker;
  //  public CapsuleCollider2D getHitColl;
    [Header("基本参数")]
    public float normalSpeed;
    public float chasingSpeed;
    public float currentSpeed;
    public float hurtForce = 3f;
    [Header("转身等待计时器")]
    public float waitTime=2f;
    public float turmWaitCounter;
    public bool isTurnWait;
    [Header("丢失追击计时器")]
    public float waitLostPlayerTime = 2f;
    public float lostPlayerCounter;
    [Header("当前状态")]
    public bool isHurt;
    public bool isDead=false;
    public BaseState currentState;
    public int moveDiretector;
    [HideInInspector] protected BaseState patrolState;
    [HideInInspector] protected BaseState chaseState;
    [Header("检测玩家")]
    public Vector3 fIndPlayerOrinOffset;
    public Vector2 findBoxSize;
    public float checkDistance;
    public LayerMask findPlayerLayermark;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        currentSpeed = normalSpeed;
        physicsCheck = GetComponent<EnemyPhysicsCheck>();
    //    getHitColl = GetComponent<CapsuleCollider2D>();
    }
    private void OnEnable()
    {
        currentState = patrolState;
        currentState.OnEnter(this);
    }
    private void FixedUpdate()
    {
        currentState.PhysicsUpdata();
        if (!isHurt && !isDead && !isTurnWait)
        {
            Move();
          //  anim.SetBool("walk", true);
        }
    }
    private void Update()
    {
        currentState.LogicUpdata();
    }
    private void OnDisable()
    {
        currentState.OnExit();
    }

    public void TurnTimeCounter()
    {
        if(isTurnWait)
            turmWaitCounter-=Time.deltaTime;
        if (turmWaitCounter < 0)
            isTurnWait = false;
    }
    public void LostPlayerCounter()
    {
        if (!FindPlayer())
            lostPlayerCounter -= Time.deltaTime;
        else
            lostPlayerCounter = waitLostPlayerTime;
    }

    public virtual void Move()
    {
        rb.velocity = new Vector2(-transform.localScale.x*Time.deltaTime*currentSpeed, rb.velocity.y);
        anim.SetBool("walk", true);
    }
    public void OnTakeDamage(Transform attackTrans)
    {
        attacker= attackTrans;
      //  Debug.Log(attackTrans.localPosition.x);
        //被击退
        isHurt = true;
        anim.SetTrigger("hurt");
        StartCoroutine(OnHurt(attackTrans));
        //rb.AddForce(new Vector2(Mathf.Clamp01(transform.localPosition.x - attackTrans.localPosition.x), 0f) * hurtForce);//float clamped = Mathf.Clamp01(value); 如果 value >1 则返回 1，<0 则返回 0
        //转身向攻击者

    }
    IEnumerator OnHurt(Transform attackTrans)
    {
        rb.AddForce(new Vector2(hurtForce* Mathf.Sign(transform.position.x - attackTrans.position.x), 0f),ForceMode2D.Impulse);//float clamped = Mathf.Clamp01(value); 如果 value >1 则返回 1，<0 则返回 0
        yield return new WaitForSeconds(0.6f);

        isHurt = false;
        if (attacker.position.x - transform.position.x < 0)
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        if (attacker.position.x - transform.position.x > 0)
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
    }
    public void Ondie()
    {
        anim.SetBool("dead",true);
        isDead = true;
        Destroy(GetComponent<CapsuleCollider2D>());
    }
    public void DestroyAfterAnimation()
    {
        Destroy(this.gameObject);
    }

    public RaycastHit2D FindPlayer()
    {
        return Physics2D.BoxCast(new Vector3((transform.localPosition.x + Mathf.Sign(transform.localScale.x) * fIndPlayerOrinOffset.x),transform.position.y+fIndPlayerOrinOffset.y,0), findBoxSize, 0, -transform.localScale, checkDistance, findPlayerLayermark);
    }
    public void SwitchState(EnemyState state)
    {
        currentState.OnExit();
        currentState = state switch
        {
            EnemyState.Patrol => patrolState,
            EnemyState.Chase => chaseState,
            _=>null
        };
        currentState.OnEnter(this);
    }
    private void OnDrawGizmosSelected()
    {
       // Gizmos.DrawWireCube(transform.position + fIndPlayerOrinOffset, findBoxSize+new Vector2(checkDistance,0));
        Gizmos.DrawWireCube(new Vector3((transform.localPosition.x + Mathf.Sign(transform.localScale.x) * fIndPlayerOrinOffset.x), transform.position.y + fIndPlayerOrinOffset.y,0), findBoxSize + new Vector2(checkDistance, 0));
        //    Gizmos.DrawWireSphere(transform.position + fIndPlayerOrinOffset, 2f);
    }
}
