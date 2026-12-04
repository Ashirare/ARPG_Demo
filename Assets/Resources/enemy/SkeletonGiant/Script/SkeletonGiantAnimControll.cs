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

    public void SetMoveType(float moveType)
    {
        animator.SetFloat(StringHashPool.MoveTypeId, moveType);
    }
    public void SetMoveTypeDuration(float moveSpeed)
    {
        animator.SetFloat(StringHashPool.MoveTypeId, moveSpeed, 0.2f, Time.deltaTime);
    }
    public void SearchInPlace()
    {
        animator.SetTrigger(StringHashPool.SearchInPlaceId);
    }

    public void Attack(int attack)
    {
        animator.SetFloat(StringHashPool.AttackTypeId, attack);
        animator.SetTrigger(StringHashPool.AttackId);

    }

}
