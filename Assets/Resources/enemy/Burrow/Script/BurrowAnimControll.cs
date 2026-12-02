using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BurrowAnimControll : AnimtorControllBase
{
    public BurrowAnimControll(Animator animator) : base(animator)
    {

    }
    public void TakeDamage()
    {
        this.animator.SetTrigger(StringHashPool.TakeDamageId);
    }

}
