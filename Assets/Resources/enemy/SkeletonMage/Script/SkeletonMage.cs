using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkeletonMage : EnemyBase
{


    public override HitForceInfo GetHitForce(uint actId, ActorInfoBase target)
    {
        return null;
    }



    public override void HitOnTarget(uint actId, ActorInfoBase target, bool checkRepeat = true)
    {
        
    }

    protected override void Attack(uint actId, DamageInfo damageInfo, ActorInfoBase target)
    {
        
    }

    protected override void AttackLater(uint actId, DamageResult damageResult)
    {
        
    }

    protected override void Die(ActorInfoBase from)
    {
        
    }


    protected override void TakeHitForce(HitForceInfo hitInfo)
    {
       
    }

}
