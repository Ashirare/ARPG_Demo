
using System;
using UnityEngine;

public enum ZeroActionId : uint
{
    GroundNormalAttack_01 = 6913,	// 
    GroundNormalAttack_02 = 6914,	// 
    GroundNormalAttack_03_01 = 6659,	// 
    GroundNormalAttack_03_02 = 6660,	// 
    GroundNormalAttack_04 = 6661,	// 
    GroundNormalAttack_05 = 6918,   // 

    AirNormalAttack_01 = 4865,	// 
    AirNormalAttack_02 = 4866,	// 
    AirNormalAttack_03 = 4867,	// 
    AirNormalAttack_04 = 4868,	// 
    GroundHeavyAttack = 18945,	// 
    AirHeavyAttack_01 = 16897,	// 
    AirHeavyAttack_02 = 16898,	// 
    DashAttack = 39425,	// 
    DashHeavyAttack = 55810,	// 
    CombatSkill_01 = 10753,	// 
    CombatSkill_02 = 10754,	// 
    CombatSkill_03 = 10755,	// 
    UltimateSkill_01 = 76289,	// 
    UltimateSkill_02 = 76290,	// 
}



public enum KatanaRes
{
    GroundAttack,
    GroundToInAirAttack,
    DashAttack
}
public class KatanaInfo : ActorInfoBase
{
    public Transform leftFoot;
    public Transform rightFoot;
    public Transform weponSocketHand;
    public KatanaAnimControll animController;



    public override void AddTarget(uint actEnum, ActorInfoBase target)
    {
        if (this.CheckTargetAttackAble(actEnum, target))
        {
            this.actAndTargets[actEnum].Add(target);
            HitMgr.Instance.ActorAttack(actEnum, this, target);
        }
    }

    public override void OnInit()
    {

    }

    public override void SetWeapon(WeaponBase weapon)
    {
        base.SetWeapon(weapon);
        weapon.transform.SetParent(this.weponSocketHand);
        weapon.transform.localPosition = Vector3.zero;
        weapon.transform.localRotation = Quaternion.identity;
    }


    public float GetActionRiseHeight(uint actEnum)
    {
        switch (actEnum)
        {
            case (uint)ZeroActionId.GroundHeavyAttack:
            case (uint)ZeroActionId.AirHeavyAttack_01:
                return 10f;

                //return 8f;
        }
        return 0;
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

    public override void TakeHitForce(HitForceInfo hitInfo)
    {

    }

    public override void Die(ActorInfoBase from)
    {

    }

    private void NormalAttack(uint actEnum, DamageInfo damageInfo, ActorInfoBase target)
    {

    }

    public float GetDamageMultiplier(uint actEnum)
    {
        return 1f;
    }

    public override DamageInfo GetDamage(uint actEnum)
    {
        DamageInfo damageBase = new DamageInfo();

        // damageBase.source = this;
        // damageBase.damageMultiplier = this.actorInfoModel.damageMultiplier;
        // damageBase.critChance = this.actorInfoModel.critChance;
        // damageBase.critDamageMultiplier = this.actorInfoModel.critDamageMultiplier;
        // damageBase.resistancePenetration = this.actorInfoModel.resistance;
        // damageBase.ignoreDefense = this.actorInfoModel.ignoreDefense;

        // switch (actEnum)
        // {
        //     case (int)KatanaAct.GroundAttack1:
        //     case (int)KatanaAct.GroundAttack2:
        //     case (int)KatanaAct.GroundAttack3:
        //     case (int)KatanaAct.GroundAttack4:
        //     case (int)KatanaAct.GroundAttack5:
        //         damageBase.baseDamage = (int)(this.actorInfoModel.attack * this.GetDamageMultiplier(actEnum));
        //         break;
        // }
        return damageBase;
    }

    public override HitForceInfo GetHitForce(uint actEnum, ActorInfoBase target)
    {
        HitForceInfo hitForceBase = new HitForceInfo();
        switch (actEnum)
        {
            case (uint)ZeroActionId.GroundNormalAttack_01:
            case (uint)ZeroActionId.GroundNormalAttack_02:
            case (uint)ZeroActionId.GroundNormalAttack_03_01:
            case (uint)ZeroActionId.GroundNormalAttack_03_02:
            case (uint)ZeroActionId.GroundNormalAttack_04:
            case (uint)ZeroActionId.GroundNormalAttack_05:
                hitForceBase.impactLevel = 1;
                hitForceBase.force = this.transform.forward * 0.5f;
                hitForceBase.force.y = 0f;
                hitForceBase.duration = 0.5f;
                break;
            case (uint)ZeroActionId.GroundHeavyAttack:
                hitForceBase.impactLevel = 1;
                hitForceBase.force = Vector3.up * GetActionRiseHeight(actEnum);
                hitForceBase.duration = 0.5f;
                hitForceBase.ignoreGravity = true;
                break;
            case (uint)ZeroActionId.AirNormalAttack_01:
            case (uint)ZeroActionId.AirNormalAttack_02:
            case (uint)ZeroActionId.AirNormalAttack_03:
                hitForceBase.impactLevel = 1;
                hitForceBase.force = Vector3.zero;
                hitForceBase.ignoreGravity = true;
                hitForceBase.restVelocityY = true;
                hitForceBase.duration = 0.3f;
                break;
            case (uint)ZeroActionId.AirNormalAttack_04:
                hitForceBase.impactLevel = 1;
                hitForceBase.force = Vector3.down;
                hitForceBase.duration = 0.1f;
                break;
            case (uint)ZeroActionId.AirHeavyAttack_02:
                hitForceBase.impactLevel = 2;
                Vector3 direction = (target.transform.position - this.transform.position).normalized * 8f;
                hitForceBase.force = direction;
                hitForceBase.force.y = 0f;
                hitForceBase.duration = 0.1f;
                break;
            case (uint)ZeroActionId.DashAttack:
                hitForceBase.impactLevel = 1;
                hitForceBase.force = this.transform.forward * 12f;
                hitForceBase.force.y = 0f;
                hitForceBase.duration = 0.1f;
                break;
            case (uint)ZeroActionId.DashHeavyAttack:
                hitForceBase.impactLevel = 1;
                hitForceBase.force = this.transform.forward * 12f;
                hitForceBase.force.y = 0f;
                hitForceBase.duration = 0.3f;
                break;
        }
        return hitForceBase;
    }

    public override void StartAct(uint actEnum)
    {
        base.StartAct(actEnum);

        if (IDCheck.Is_WeaponUse(actEnum))
        {
            this.weapon.EnterAttack(actEnum);
        }


        switch (actEnum)
        {
            case (uint)ZeroActionId.GroundNormalAttack_03_01:
                SphereCollider ga31HitBox = HitBoxMgr.Instance.GetSphereCollider(1f, rightFoot.position);
                HitBoxMgr.Instance.LinearCastAttack(
                    ga31HitBox.gameObject,
                    this,
                    actEnum,
                    transform.forward * 2,
                    1f
                ).StartAttack();
                break;
            case (uint)ZeroActionId.GroundNormalAttack_03_02:
                SphereCollider ga32HitBox = HitBoxMgr.Instance.GetSphereCollider(1f, leftFoot.position);
                HitBoxMgr.Instance.LinearCastAttack(
                    ga32HitBox.gameObject,
                    this,
                    actEnum,
                    transform.forward * 2,
                    1f
                ).StartAttack();
                break;
            case (uint)ZeroActionId.GroundNormalAttack_04:
                SphereCollider ga4HitBox = HitBoxMgr.Instance.GetSphereCollider(1f, rightFoot.position);
                HitBoxMgr.Instance.LinearCastAttack(
                    ga4HitBox.gameObject,
                    this,
                    actEnum,
                    transform.forward * 3,
                    1f
                ).StartAttack();
                break;
            case (uint)ZeroActionId.GroundHeavyAttack:
                HitBoxMgr.Instance.SphereCheck(
                    this,
                     actEnum,
                     this.transform.position + this.transform.forward,
                      1.5f);
                break;
            case (uint)ZeroActionId.AirHeavyAttack_02:
                HitBoxMgr.Instance.SphereCheck(
                    this,
                     actEnum,
                     this.transform.position,
                      2f);
                break;
            case (uint)ZeroActionId.DashAttack:
                CapsuleCollider daHitBox = HitBoxMgr.Instance.GetCapsuleCollider(
                    2f,
                    0.5f,
                    0,
                    this.transform.position + this.transform.forward + this.transform.up,
                    this.transform.rotation);
                HitBoxMgr.Instance.LinearCastAttack(
                    daHitBox.gameObject,
                    this,
                    actEnum,
                    transform.forward * 16,
                    0.3f
                ).StartAttack();
                break;
            case (uint)ZeroActionId.DashHeavyAttack:
                CapsuleCollider dsaHitBox = HitBoxMgr.Instance.GetCapsuleCollider(
                        2f,
                        1f,
                        direction: 2,
                        this.transform.position + this.transform.forward + this.transform.up,
                        this.transform.rotation);
                HitBoxMgr.Instance.LinearCastAttack(
                    dsaHitBox.gameObject,
                    this,
                    actEnum,
                    transform.forward * 10,
                    1f
                ).StartAttack();
                break;
            case (uint)ZeroActionId.CombatSkill_01:
                SphereCollider skHitBox1 = HitBoxMgr.Instance.GetSphereCollider(
                    1f,
                    this.transform.position + this.transform.forward + this.transform.up
                    );
                HitBoxMgr.Instance.LinearCastAttack(
                    skHitBox1.gameObject,
                    this,
                    actEnum,
                    transform.forward * 6,
                    2f
                ).StartAttack();
                break;
            case (uint)ZeroActionId.CombatSkill_02:
                SphereCollider skHitBox2 = HitBoxMgr.Instance.GetSphereCollider(
                    1f,
                    this.transform.position + this.transform.forward + this.transform.up
                    );
                HitBoxMgr.Instance.LinearCastAttack(
                    skHitBox2.gameObject,
                    this,
                    actEnum,
                    transform.forward * 6,
                    2f
                ).StartAttack();
                break;
            case (uint)ZeroActionId.CombatSkill_03:
                SphereCollider skHitBox3 = HitBoxMgr.Instance.GetSphereCollider(
                    1f,
                    this.transform.position + this.transform.forward + this.transform.up
                    );
                HitBoxMgr.Instance.LinearCastAttack(
                    skHitBox3.gameObject,
                    this,
                    actEnum,
                    transform.forward * 10,
                    2f
                ).StartAttack();
                break;
        }

    }

    public override void EndAct(uint actEnum)
    {

        if (IDCheck.Is_WeaponUse((uint)actEnum))
        {
            this.weapon.ExitAttack(actEnum);
        }

        base.EndAct(actEnum);
    }

}
