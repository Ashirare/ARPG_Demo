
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


        // if (IDCheck.Is_WeaponUse(actEnum))
        // {
        //     this.weapon.EnterAttack(actEnum);
        // }


        switch (actEnum)
        {
            case (uint)ZeroActionId.GroundNormalAttack_01:
                StartGroundNormalAttack01(actEnum);
                break;
            case (uint)ZeroActionId.GroundNormalAttack_02:
                StartGroundNormalAttack02(actEnum);
                break;
            case (uint)ZeroActionId.GroundNormalAttack_03:
                StartGroundNormalAttack03(actEnum);
                break;
            case (uint)ZeroActionId.GroundNormalAttack_04_01:
                StartGroundNormalAttack04_01(actEnum);
                break;
            case (uint)ZeroActionId.GroundNormalAttack_04_02:
                StartGroundNormalAttack04_02(actEnum);
                break;
            case (uint)ZeroActionId.GroundNormalAttack_05:
                StartGroundNormalAttack05(actEnum);
                break;
            case (uint)ZeroActionId.AirNormalAttack_01:
                StartAirNormalAttack01(actEnum);
                break;
            case (uint)ZeroActionId.AirNormalAttack_02:
                StartAirNormalAttack02(actEnum);
                break;
            case (uint)ZeroActionId.AirNormalAttack_03:
                StartAirNormalAttack03(actEnum);
                break;
            case (uint)ZeroActionId.AirNormalAttack_04:
                StartAirNormalAttack04(actEnum);
                break;
            case (uint)ZeroActionId.GroundHeavyAttack:
                StartGroundHeavyAttack(actEnum);
                break;
            case (uint)ZeroActionId.AirHeavyAttack_02:
                StartAirHeavyAttack02(actEnum);
                break;
            case (uint)ZeroActionId.DashAttack:
                StartDashAttack(actEnum);
                break;
            case (uint)ZeroActionId.DashHeavyAttack:
                StartDashHeavyAttack(actEnum);
                break;
            case (uint)ZeroActionId.CombatSkill_01:
                StartCombatSkill01(actEnum);
                break;
            case (uint)ZeroActionId.CombatSkill_02:
                StartCombatSkill02(actEnum);
                break;
            case (uint)ZeroActionId.CombatSkill_03:
                StartCombatSkill03(actEnum);
                break;
            case (uint)ZeroActionId.UltimateSkill_01:
                StartUltimateSkill01(actEnum);
                break;
            case (uint)ZeroActionId.UltimateSkill_02:
                StartUltimateSkill02(actEnum);
                break;
        }

    }

    private void StartGroundNormalAttack01(uint actEnum)
    {
        SphereCollider hitBox = HitBoxMgr.Instance.GetSphereCollider(
            this,
            actEnum,
            1f,
            transform.position + transform.up + transform.right * 2f + transform.forward);
        HitBoxMgr.Instance.RotatingCastAttack(
            hitBox.gameObject,
            transform,
            transform.up,
            RotatingCastObj.RotationDirection.Negative,
            duration: 0.2f,
            angularSpeed: 720f).StartAttack();
    }

    private void StartGroundNormalAttack02(uint actEnum)
    {
        SphereCollider hitBox = HitBoxMgr.Instance.GetSphereCollider(
            this,
            actEnum,
            1f,
            transform.position + transform.up + transform.right * -2f + transform.forward);
        HitBoxMgr.Instance.RotatingCastAttack(
            hitBox.gameObject,
            transform,
            Vector3.up,
            RotatingCastObj.RotationDirection.Positive,
            duration: 0.2f,
            angularSpeed: 720f).StartAttack();
    }

    private void StartGroundNormalAttack03(uint actEnum)
    {
        SphereCollider hitBox = HitBoxMgr.Instance.GetSphereCollider(this, actEnum, 1f, rightFoot.position);
        HitBoxMgr.Instance.LinearCastAttack(hitBox.gameObject, transform.forward * 2f, 1f).StartAttack();
    }

    private void StartGroundNormalAttack04_01(uint actEnum)
    {
        SphereCollider hitBox = HitBoxMgr.Instance.GetSphereCollider(this, actEnum, 0.5f, leftFoot.position);
        HitBoxMgr.Instance.LinearCastAttack(hitBox.gameObject, transform.forward * 2f, 1f).StartAttack();
    }

    private void StartGroundNormalAttack04_02(uint actEnum)
    {
        SphereCollider hitBox = HitBoxMgr.Instance.GetSphereCollider(this, actEnum, 1f, rightFoot.position);
        HitBoxMgr.Instance.LinearCastAttack(hitBox.gameObject, transform.forward * 3f, 1f).StartAttack();
    }

    private void StartGroundNormalAttack05(uint actEnum)
    {
        SphereCollider hitBox = HitBoxMgr.Instance.GetSphereCollider(
            this,
            actEnum,
            1.5f,
            transform.position + transform.up + transform.right * -2f + transform.forward);
        HitBoxMgr.Instance.RotatingCastAttack(
            hitBox.gameObject,
            transform,
            Vector3.up,
            RotatingCastObj.RotationDirection.Positive,
            duration: 0.2f,
            angularSpeed: 720f).StartAttack();
    }

    private void StartAirNormalAttack01(uint actEnum)
    {
        Vector3 startPosition = transform.position + transform.forward - transform.up;
        SphereCollider hitBox = HitBoxMgr.Instance.GetSphereCollider(this, actEnum, 1f, startPosition);
        HitBoxMgr.Instance.LinearCastAttack(hitBox.gameObject, transform.up * 4f, 0.5f).StartAttack();
    }

    private void StartAirNormalAttack02(uint actEnum)
    {
        Vector3 startPosition = transform.position + transform.forward - transform.up;
        SphereCollider hitBox = HitBoxMgr.Instance.GetSphereCollider(this, actEnum, 1f, startPosition);
        HitBoxMgr.Instance.LinearCastAttack(hitBox.gameObject, transform.up * 4f, 0.5f).StartAttack();
    }

    private void StartAirNormalAttack03(uint actEnum)
    {
        Vector3 startPosition = transform.position + transform.forward - transform.up;
        SphereCollider hitBox = HitBoxMgr.Instance.GetSphereCollider(this, actEnum, 1f, startPosition);
        HitBoxMgr.Instance.LinearCastAttack(hitBox.gameObject, transform.up * 4f, 0.5f).StartAttack();
    }

    private void StartAirNormalAttack04(uint actEnum)
    {
        Vector3 startPosition = headPos.position + transform.forward + transform.up;
        SphereCollider hitBox = HitBoxMgr.Instance.GetSphereCollider(this, actEnum, 1f, startPosition);
        HitBoxMgr.Instance.LinearCastAttack(hitBox.gameObject, transform.up * -4f, 0.5f).StartAttack();
    }

    private void StartGroundHeavyAttack(uint actEnum)
    {
        HitBoxMgr.Instance.SphereCheck(this, actEnum, transform.position + transform.forward, 1.5f);
    }

    private void StartAirHeavyAttack02(uint actEnum)
    {
        HitBoxMgr.Instance.SphereCheck(this, actEnum, transform.position, 2f);
    }

    private void StartDashAttack(uint actEnum)
    {
        CapsuleCollider hitBox = HitBoxMgr.Instance.GetCapsuleCollider(
            this,
            actEnum,
            2f,
            0.5f,
            0,
            transform.position + transform.forward + transform.up,
            transform.rotation);
        HitBoxMgr.Instance.LinearCastAttack(hitBox.gameObject, transform.forward * 16f, 0.3f).StartAttack();
    }

    private void StartDashHeavyAttack(uint actEnum)
    {
        CapsuleCollider hitBox = HitBoxMgr.Instance.GetCapsuleCollider(
            this,
            actEnum,
            2f,
            1f,
            2,
            transform.position + transform.forward + transform.up,
            transform.rotation);
        HitBoxMgr.Instance.LinearCastAttack(hitBox.gameObject, transform.forward * 10f, 1f).StartAttack();
    }

    private void StartCombatSkill01(uint actEnum)
    {
        SphereCollider hitBox = HitBoxMgr.Instance.GetSphereCollider(
            this,
            actEnum,
            1f,
            transform.position + transform.forward + transform.up);
        HitBoxMgr.Instance.LinearCastAttack(hitBox.gameObject, transform.forward * 6f, 2f).StartAttack();
    }

    private void StartCombatSkill02(uint actEnum)
    {
        SphereCollider hitBox = HitBoxMgr.Instance.GetSphereCollider(
            this,
            actEnum,
            1f,
            transform.position + transform.forward + transform.up);
        HitBoxMgr.Instance.LinearCastAttack(hitBox.gameObject, transform.forward * 6f, 2f).StartAttack();
    }

    private void StartCombatSkill03(uint actEnum)
    {
        SphereCollider hitBox = HitBoxMgr.Instance.GetSphereCollider(
            this,
            actEnum,
            1.5f,
            transform.position + transform.forward + transform.up);
        HitBoxMgr.Instance.LinearCastAttack(hitBox.gameObject, transform.forward * 10f, 2f).StartAttack();
    }

    private void StartUltimateSkill01(uint actEnum)
    {
        HitBoxMgr.Instance.SphereCheck(this, actEnum, transform.position, 4f, false);
    }

    private void StartUltimateSkill02(uint actEnum)
    {
        HitBoxMgr.Instance.SphereCheck(this, actEnum, transform.position, 5f);
    }

    public override void EndAct(uint actEnum)
    {

        base.EndAct(actEnum);

    }

    protected override void CalculateDamageMultiplier()
    {
        ActorSpecialDataProxy asp = GameFacde.Instance.RetrieveProxy(DataModelNames.ACTOR_SPECIAL_PROXY) as ActorSpecialDataProxy;
        CharacterSnapshotProxy characterSnapshotProxy = GameFacde.Instance.RetrieveProxy(DataModelNames.CHARACTER_SNAPSHOT_PROXY) as CharacterSnapshotProxy;
        CharacterInstanceProxy characterInstanceProxy = GameFacde.Instance.RetrieveProxy(DataModelNames.CHARACTER_INSTANCE_PROXY) as CharacterInstanceProxy;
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
