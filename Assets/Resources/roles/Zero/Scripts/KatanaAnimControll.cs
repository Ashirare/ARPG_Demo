using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KatanaAnimControll : AnimtorControllBase
{

    public KatanaAnimControll(Animator animator) : base(animator)
    {

    }

    public void SetMoveSpeedDuration(float moveSpeed)
    {
        animator.SetFloat(StringHashPool.MoveTypeId, moveSpeed, 0.3f, Time.deltaTime);
    }

    public void SetMoveSpeed(float moveSpeed)
    {
        animator.SetFloat(StringHashPool.MoveTypeId, moveSpeed);
    }
    public void SetMoveDistance(float moveDistance)
    {
        animator.SetFloat(StringHashPool.MoveDistanceId, moveDistance);
    }

    public void SetGrounded(bool grounded)
    {
        animator.SetBool(StringHashPool.GroundedId, grounded);
    }
    public void SetOnMove(bool onMove)
    {
        animator.SetBool(StringHashPool.OnMoveId, onMove);
    }
    public void Jump()
    {
        animator.SetTrigger(StringHashPool.JumpId);
    }
    public void SetVerticalVelocity(float velocity)
    {
        animator.SetFloat(StringHashPool.VelocityYId, velocity);
    }
    public void SetFallDistance(float startY)
    {
        animator.SetFloat(StringHashPool.FallDistanceId, startY);
    }

    public void Turn()
    {
        animator.SetTrigger(StringHashPool.TurnId);
    }

    public float getMoveSpeed()
    {
        return animator.GetFloat(StringHashPool.MoveTypeId);
    }

    public void Attack()
    {
        animator.SetTrigger(StringHashPool.AttackId);
    }
    public void StrongAttack()
    {
        animator.SetTrigger(StringHashPool.StrongAttackId);
    }

    public bool CanTurn()
    {
        return animator.GetCurrentAnimatorStateInfo(0).IsName("Base Layer.Move.Moving");
    }

    public void Skill(int skillId)
    {
        animator.SetInteger(StringHashPool.SkillIdCountId, skillId);
        animator.SetTrigger(StringHashPool.SkillId);
    }

    public void UltimateSkill()
    {
        animator.SetTrigger(StringHashPool.UltimateSkillId);
    }
}
