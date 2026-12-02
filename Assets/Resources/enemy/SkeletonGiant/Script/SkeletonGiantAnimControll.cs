using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkeletonGiantAnimControll : AnimtorControllBase
{
    public SkeletonGiantAnimControll(Animator animator) : base(animator)
    {

    }

    public void TakeDamage()
    {
        animator.SetTrigger(StringHashPool.TakeDamageId);
    }

    public void SetMoveSpeedDuration(float moveSpeed)
    {
        animator.SetFloat(StringHashPool.MoveTypeId, moveSpeed, 0.3f, Time.deltaTime);
    }

}
