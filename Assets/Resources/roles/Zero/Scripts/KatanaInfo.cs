
using System;
using System.Collections.Generic;
using UnityEngine;

public enum ZeroActionId : uint
{
    GroundNormalAttack_01 = 6913,	// 
    GroundNormalAttack_02 = 6914,	// 
    GroundNormalAttack_03 = 6659,	// 
    GroundNormalAttack_04_01 = 6660,	// 
    GroundNormalAttack_04_02 = 6661,	// 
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

public class KatanaInfo : CharacterBase
{
    public Transform leftFoot;
    public Transform rightFoot;
    public Transform weponSocketHand;
    public KatanaAnimControll animController;



    public override void HitOnTarget(uint actEnum, ActorInfoBase target, bool checkRepeat = true)
    {
        if (!checkRepeat)
        {
            HitMgr.Instance.ActorAttack(actEnum, this, target);
        }
        else if (this.CheckTargetAttackAble(actEnum, target))
        {
            this.actAndTargets[actEnum].Add(target);
            HitMgr.Instance.ActorAttack(actEnum, this, target);
        }
    }

    protected override void OnInit()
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


    protected override void Attack(uint actEnum, DamageInfo damageInfo, ActorInfoBase target)
    {

    }

    protected override void AttackLater(uint actEnum, DamageResult damageResult)
    {

    }

    protected override void TakeDamage(DamageResult damageResult)
    {

    }

    protected override void TakeHitForce(HitForceInfo hitInfo)
    {

    }

    protected override void Die(ActorInfoBase from)
    {

    }


    public override HitForceInfo GetHitForce(uint actEnum, ActorInfoBase target)
    {
        HitForceInfo hitForceBase = new HitForceInfo();
        switch (actEnum)
        {
            case (uint)ZeroActionId.GroundNormalAttack_01:
            case (uint)ZeroActionId.GroundNormalAttack_02:
            case (uint)ZeroActionId.GroundNormalAttack_03:
            case (uint)ZeroActionId.GroundNormalAttack_04_01:
            case (uint)ZeroActionId.GroundNormalAttack_04_02:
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
                hitForceBase.force = (target.transform.position - this.transform.position).normalized * 8f;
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
            case (uint)ZeroActionId.UltimateSkill_01:
                hitForceBase.impactLevel = 1;
                hitForceBase.force = (this.transform.position - target.transform.position).normalized * 6f;
                hitForceBase.force.y = 4f;
                hitForceBase.duration = 0.3f;
                break;
            case (uint)ZeroActionId.UltimateSkill_02:
                hitForceBase.impactLevel = 2;
                hitForceBase.force = (target.transform.position - this.transform.position).normalized * 15f;
                hitForceBase.force.y = 0;
                hitForceBase.duration = 0.2f;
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
            case (uint)ZeroActionId.GroundNormalAttack_03:
                SphereCollider ga31HitBox = HitBoxMgr.Instance.GetSphereCollider(1f, rightFoot.position);
                HitBoxMgr.Instance.LinearCastAttack(
                    ga31HitBox.gameObject,
                    this,
                    actEnum,
                    transform.forward * 2,
                    1f
                ).StartAttack();
                break;
            case (uint)ZeroActionId.GroundNormalAttack_04_01:
                SphereCollider ga32HitBox = HitBoxMgr.Instance.GetSphereCollider(1f, leftFoot.position);
                HitBoxMgr.Instance.LinearCastAttack(
                    ga32HitBox.gameObject,
                    this,
                    actEnum,
                    transform.forward * 2,
                    1f
                ).StartAttack();
                break;
            case (uint)ZeroActionId.GroundNormalAttack_04_02:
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
            case (uint)ZeroActionId.UltimateSkill_01:
                HitBoxMgr.Instance.SphereCheck(
                this,
                    actEnum,
                    this.transform.position,
                    4f,
                    false);
                break;
            case (uint)ZeroActionId.UltimateSkill_02:
                HitBoxMgr.Instance.SphereCheck(
                    this,
                     actEnum,
                     this.transform.position,
                      5f);
                break;
        }

    }

    protected override void CalculateDamageMultiplier()
    {
        ActorSpecialDataProxy asp = GameFacde.Instance.RetrieveProxy(DataModelNames.ACTOR_SPECIAL_DATA) as ActorSpecialDataProxy;
        CharacterSnapshotProxy characterSnapshotProxy = GameFacde.Instance.RetrieveProxy(DataModelNames.CHARACTER_SNAPSHOT_DATA) as CharacterSnapshotProxy;
        CharacterInstanceProxy characterInstanceProxy = GameFacde.Instance.RetrieveProxy(DataModelNames.CHARACTER_INSTANCE_DATA) as CharacterInstanceProxy;
        CharacterInstanceModel characterInstance = characterInstanceProxy.GetCharacterInstance(this.actorInstanceId);
        uint characterId = characterInstanceProxy.GetCharacterIdByInstanceId(this.actorInstanceId);

        foreach (ZeroActionId actionId in Enum.GetValues(typeof(ZeroActionId)))
        {
            uint actEnum = (uint)actionId;
            string actKey = GetActKey(actEnum);
            if (string.IsNullOrEmpty(actKey))
            {
                continue;
            }

            int skillLevel;
            switch (actionId)
            {
                case ZeroActionId.CombatSkill_01:
                case ZeroActionId.CombatSkill_02:
                case ZeroActionId.CombatSkill_03:
                    skillLevel = characterInstance.SkillLevel;
                    break;
                case ZeroActionId.UltimateSkill_01:
                case ZeroActionId.UltimateSkill_02:
                    skillLevel = characterInstance.UltimateSkillLevel;
                    break;
                case ZeroActionId.GroundHeavyAttack:
                case ZeroActionId.AirHeavyAttack_01:
                case ZeroActionId.AirHeavyAttack_02:
                case ZeroActionId.DashHeavyAttack:
                    skillLevel = characterInstance.HeavyAttackLevel;
                    break;
                default:
                    skillLevel = characterInstance.NormalAttackLevel;
                    break;
            }

            float rate = asp.GetFloat(characterId, actKey)
                         + skillLevel * asp.GetFloat(characterId, actKey + "Grow");
            characterSnapshotProxy.SetCharacterActRate(this.actorInstanceId, actEnum, rate);
        }

    }


    private string GetActKey(uint actEnum)
    {
        switch (actEnum)
        {
            case (uint)ZeroActionId.GroundNormalAttack_01:
                return "GroundAttack1Rate";
            case (uint)ZeroActionId.GroundNormalAttack_02:
                return "GroundAttack2Rate";
            case (uint)ZeroActionId.GroundNormalAttack_03:
                return "GroundAttack3Rate";
            case (uint)ZeroActionId.GroundNormalAttack_04_01:
                return "GroundAttack4_1Rate";
            case (uint)ZeroActionId.GroundNormalAttack_04_02:
                return "GroundAttack4_2Rate";
            case (uint)ZeroActionId.GroundNormalAttack_05:
                return "GroundAttack5Rate";
            case (uint)ZeroActionId.AirNormalAttack_01:
                return "AirAtack1Rate";
            case (uint)ZeroActionId.AirNormalAttack_02:
                return "AirAtack2Rate";
            case (uint)ZeroActionId.AirNormalAttack_03:
                return "AirAtack3Rate";
            case (uint)ZeroActionId.AirNormalAttack_04:
                return "AirAtack4Rate";
            case (uint)ZeroActionId.GroundHeavyAttack:
                return "GroundHeavyAttackRate";
            case (uint)ZeroActionId.AirHeavyAttack_01:
                return "AirHeavyAttack1Rate";
            case (uint)ZeroActionId.AirHeavyAttack_02:
                return "AirHeavyAttack2Rate";
            case (uint)ZeroActionId.DashAttack:
                return "DashAttackRate";
            case (uint)ZeroActionId.DashHeavyAttack:
                return "DashHeavyAttackRate";
            case (uint)ZeroActionId.CombatSkill_01:
                return "SKill1_1Rate";
            case (uint)ZeroActionId.CombatSkill_02:
                return "SKill1_2Rate";
            case (uint)ZeroActionId.CombatSkill_03:
                return "SKill1_3Rate";
            case (uint)ZeroActionId.UltimateSkill_01:
                return "UltimateSkill1_1Rate";
            case (uint)ZeroActionId.UltimateSkill_02:
                return "UltimateSkill1_2Rate";
        }


        return "";
    }
}
