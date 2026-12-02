using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BurrowInfo : EnemyBase
{

    public override HitForceInfo GetHitForce(uint actEnum, ActorInfoBase target)
    {
        HitForceInfo hitForceBase = new HitForceInfo();
        hitForceBase.force = Vector3.zero;
        hitForceBase.impactLevel = 1;
        hitForceBase.duration = 0.5f;

        return hitForceBase;
    }

    public override void HitOnTarget(uint actEnum, ActorInfoBase target, bool checkRepeat = true)
    {

    }


    public override DamageInfo GetDamageInfo(uint actId)
    {
        throw new System.NotImplementedException();
    }

    public override DamageResult GetDamageResult(DamageInfo damageInfo)
    {
        throw new System.NotImplementedException();
    }

    protected override void OnInit()
    {
        throw new System.NotImplementedException();
    }

    protected override void Attack(uint actId, DamageInfo damageInfo, ActorInfoBase target)
    {
        throw new System.NotImplementedException();
    }

    protected override void AttackLater(uint actId, DamageResult damageResult)
    {
        throw new System.NotImplementedException();
    }

    protected override void TakeDamage(DamageResult damageResult)
    {
        throw new System.NotImplementedException();
    }

    protected override void TakeHitForce(HitForceInfo hitInfo)
    {
        throw new System.NotImplementedException();
    }

    protected override void Die(ActorInfoBase from)
    {
        throw new System.NotImplementedException();
    }
}
