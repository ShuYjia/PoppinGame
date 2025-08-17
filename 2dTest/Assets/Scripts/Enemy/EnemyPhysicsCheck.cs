using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyPhysicsCheck : PhysicsCheck
{
    public bool isRightForwardOnGround;
    public bool isLeftForwardOnGround;
    public Vector2 rightForwardOffset;
    public Vector2 leftForwardOffset;
    protected override void Check()
    {
        base.Check(); 
        isLeftForwardOnGround = Physics2D.OverlapCircle((Vector2)transform.position + leftForwardOffset, checkRaduis, groundLayer);
        isRightForwardOnGround = Physics2D.OverlapCircle((Vector2)transform.position + rightForwardOffset, checkRaduis, groundLayer);
    }
    public override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();
        Gizmos.DrawWireSphere((Vector2)transform.position + leftForwardOffset, checkRaduis);
        Gizmos.DrawWireSphere((Vector2)transform.position + rightForwardOffset, checkRaduis);
    }
}
