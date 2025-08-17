using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoarPatrolState : BaseState
{    
    public override void OnEnter(Enemy enemy)
    {
        currentEnemy = enemy;
        currentEnemy.anim.SetBool("walk",true);
        currentEnemy.currentSpeed = currentEnemy.normalSpeed;
        currentEnemy.moveDiretector = (int)currentEnemy.transform.localScale.x;
    }
    public override void LogicUpdata()
    {
        if(currentEnemy.FindPlayer())
        {
            currentEnemy.SwitchState(EnemyState.Chase);  
        }

    }

    public override void OnExit()
    {
        currentEnemy.anim.SetBool("walk",false);
    }

    public override void PhysicsUpdata()
    {
        //检测是否撞墙,是否前方是悬崖并等待后转身
        if (currentEnemy.physicsCheck.touchedLeftWall && currentEnemy.transform.localScale.x > 0 || (currentEnemy.physicsCheck.touchedRightWall && currentEnemy.transform.localScale.x < 0)||(!currentEnemy.physicsCheck.isLeftForwardOnGround&& currentEnemy.transform.localScale.x > 0 )|| (!currentEnemy.physicsCheck.isRightForwardOnGround&& currentEnemy.transform.localScale.x < 0))
        {
            currentEnemy.isTurnWait = true;
            currentEnemy.anim.SetBool("walk", false);
            currentEnemy.TurnTimeCounter();
            if (currentEnemy.isTurnWait == false)
            {
                currentEnemy.transform.localScale = new Vector3(-currentEnemy.transform.localScale.x, currentEnemy.transform.localScale.y, currentEnemy.transform.localScale.z);
                currentEnemy.turmWaitCounter = currentEnemy.waitTime;
            }
        }else
            currentEnemy.isTurnWait = false;
    }
}
