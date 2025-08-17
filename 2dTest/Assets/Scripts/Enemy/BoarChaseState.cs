using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoarChaseState : BaseState
{
    public override void OnEnter(Enemy enemy)
    {
        currentEnemy = enemy;
        //  Debug.Log("sa");
        currentEnemy.currentSpeed = currentEnemy.chasingSpeed;
        currentEnemy.anim.SetBool("Run", true);
        currentEnemy.isTurnWait = false;
        //currentEnemy.transform.localScale = new Vector3(-currentEnemy.transform.localScale.x * Mathf.Sign(currentEnemy.transform.position.x - currentEnemy.FindPlayer().transform.position.x), currentEnemy.transform.localScale.y, currentEnemy.transform.localScale.z);//transform.position.x - attackTrans.position.x
        //Debug.Log(0.1+-currentEnemy.transform.localScale.x * Mathf.Sign(currentEnemy.transform.position.x - currentEnemy.FindPlayer().transform.position.x));
    
    }
    public override void LogicUpdata()
    {
        currentEnemy.LostPlayerCounter();
        if (currentEnemy.physicsCheck.touchedLeftWall && currentEnemy.transform.localScale.x > 0 || (currentEnemy.physicsCheck.touchedRightWall && currentEnemy.transform.localScale.x < 0) || (!currentEnemy.physicsCheck.isLeftForwardOnGround && currentEnemy.transform.localScale.x > 0) || (!currentEnemy.physicsCheck.isRightForwardOnGround && currentEnemy.transform.localScale.x < 0))
            currentEnemy.transform.localScale = new Vector3(-currentEnemy.transform.localScale.x, currentEnemy.transform.localScale.y, currentEnemy.transform.localScale.z);
            //currentEnemy.currentSpeed = 0;
 

    
     //   currentEnemy.isTurnWait = false;
     if (currentEnemy.lostPlayerCounter <= 0)
            currentEnemy.SwitchState(EnemyState.Patrol);
    }
    

    public override void PhysicsUpdata()
    {
    }

    public override void OnExit()
    {
        currentEnemy.anim.SetBool("Run",false);
    }

}
