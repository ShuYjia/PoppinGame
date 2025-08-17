using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PhysicsCheck : MonoBehaviour
{
    [Header("相关参数")]
    public Vector2 buttemOffset;
    public float checkRaduis=0.2f;
    public LayerMask groundLayer;
    public Vector2 leftOffset;
    public Vector2 rightOffset;
    [Header("当前状态")]
    public bool isGround;
    public bool touchedLeftWall;
    public bool touchedRightWall;
    private void Update()
    {
        Check();
    }

    protected virtual void Check()
    {
        //检测地面
        isGround = Physics2D.OverlapCircle((Vector2)transform.position+buttemOffset, checkRaduis, groundLayer);
        //检测墙体
        touchedLeftWall=Physics2D.OverlapCircle((Vector2)transform.position+leftOffset, checkRaduis, groundLayer);
        touchedRightWall=Physics2D.OverlapCircle((Vector2)transform.position+rightOffset, checkRaduis, groundLayer);
    }
    public virtual void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere((Vector2)transform.position + buttemOffset, checkRaduis);
        Gizmos.DrawWireSphere((Vector2)transform.position + leftOffset, checkRaduis);
        Gizmos.DrawWireSphere((Vector2)transform.position + rightOffset, checkRaduis);
    }
}
