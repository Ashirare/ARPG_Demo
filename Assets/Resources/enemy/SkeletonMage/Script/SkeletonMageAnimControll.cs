using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkeletonMageAnimControll : AnimtorControllBase
{
    public SkeletonMageAnimControll(Animator animator) : base(animator)
    {
    }
    public void TakeDamage()
    {
        animator.SetTrigger(StringHashPool.TakeDamageId);
    }
}
