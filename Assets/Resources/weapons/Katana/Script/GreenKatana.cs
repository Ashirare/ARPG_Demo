using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GreenKatana : WeaponBase
{
    private CapsuleCollider wpCollider;

    private uint curActEnum;
    void Awake()
    {
        wpCollider = GetComponent<CapsuleCollider>();
        wpCollider.enabled = false;
    }

    public override void EnterAttack(uint actEnum)
    {
        curActEnum = actEnum;
        wpCollider.enabled = true;
    }

    public override void ExitAttack(uint actEnum)
    {

        wpCollider.enabled = false;
    }

    private void OnTriggerEnter(Collider other)
    {

        this.owner.HitOnTarget(curActEnum, other.GetComponent<ActorInfoBase>());
    }

    public override void Attack(uint actEnum, DamageInfo damageInfo, ActorInfoBase target)
    {

    }

    public override void AttackLater(uint actEnum, DamageResult damageResult)
    {

    }

    public override void TakeDamage(DamageResult damageResult)
    {

    }
}
