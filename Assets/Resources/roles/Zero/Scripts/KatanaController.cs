
using UnityEngine;


public class KatanaController : PlayerControllBase
{
    public KatanaInfo katanaInfo;

    public float attackAdsorptionRadius = 2f;
    private KatanaAnimControll animControll;
    private Animator animator;
    private ActorInfoBase targetEnemy = null;

    private int skillCount = 0;
    protected override void Awake()
    {
        base.Awake();
        //navMeshAgent = GetComponent<NavMeshAgent>();
        katanaInfo = GetComponent<KatanaInfo>();
        animator = GetComponent<Animator>();
        animControll = new KatanaAnimControll(animator);

        katanaInfo.animController = animControll;
        lastVerticalVelocity = 1f;

    }
    private void OnEnable()
    {
        //this.animControll.SetMoveSpeed(1f);
        EventMgr.Instance.On<float>(ActorAction.ResetMoveThreshold, SetMoveThreshold);
        EventMgr.Instance.On<float>(ActorAction.ResetRotationThreshold, SetRotationThreshold);
        EventMgr.Instance.On<bool>(ActorAction.IgnoreMoveInput, SetIgnoreMoveInput);
        EventMgr.Instance.On<bool>(ActorAction.IgnoreGravity, SetIgnoreGravity);
        EventMgr.Instance.On("EnterIdle", Idle);
    }

    protected override void Update()
    {
        base.Update();
        //this.katanaInfo.statePos.position.Set(this.transform.position.x, this.katanaInfo.statePos.position.y, this.transform.position.z);
        if (targetEnemy != null || moveInput.sqrMagnitude <= 0.001f || rotationThreshold <= 0f)
        {
            OnRotation(Vector3.zero);
        }

        bool isMoving = moveInput.sqrMagnitude > 0.001f;
        if (isMoving)
        {
            lastMoveType = sprinting ? 3f : walking ? 1f : 2f;
            animControll.SetMoveSpeedDuration(lastMoveType);
            animControll.SetOnMove(true);
        }
        else
        {
            animControll.SetMoveSpeed(lastMoveType);
            animControll.SetOnMove(false);
        }
        animControll.SetMoveDistance(curMoveDistance);
        animControll.SetVerticalVelocity(moveVelocity.y);
        animControll.SetGrounded(onGround);
    }

    public override void Attack()
    {
        if (onGround)
        {
            animControll.Attack();
        }
        else //if (!onAttack)
        {
            if (curAttackCount < maxInAirAttackCount)
            {
                animControll.Attack();
            }
            else
            {
                animControll.StrongAttack();
            }

        }
    }

    public override void StrongAttack()
    {
        animControll.StrongAttack();
    }

    private void StartAttack(int actiEnum)
    {
        uint actEnum = (uint)actiEnum;
        //RotateToAttackTarget();
        if (!IDCheck.Is_DashAttack(actEnum) && !IDCheck.Is_UltimateSkillAttack(actEnum))
        {
            RotateToAttackTarget();
            if (targetEnemy != null)
            {
                this.transform.LookAt(targetEnemy.transform);
            }
        }

        if (!IDCheck.Is_GroundAttack(actEnum) && IDCheck.Is_NormalAttack(actEnum))
        {
            curAttackCount++;
        }
        switch (actEnum)
        {
            case (uint)ZeroActionId.CombatSkill_01:
                skillCount = 1;
                break;
            case (uint)ZeroActionId.CombatSkill_02:
                skillCount = 2;
                break;
            case (uint)ZeroActionId.CombatSkill_03:
                skillCount = 0;
                break;
        }

        float riseHeight = this.katanaInfo.GetActionRiseHeight(actEnum);
        if (riseHeight > 0f)
        {
            Rise(riseHeight);
        }

        this.katanaInfo.StartAct(actEnum);

    }
    private void EndAttack(int actiEnum)
    {
        uint actEnum = (uint)actiEnum;
        // if (IDCheck.Is_GroundAttack(actEnum))
        // {

        // }

        this.katanaInfo.EndAct(actEnum);
    }

    /// <summary>请求跳跃；实际起跳时机仍由 Animator 中的 JumpStart 动画事件决定。</summary>
    public override void Jump()
    {
        if (onGround)
        {
            animControll.Jump();
        }
        else if (curJumpCount < maxInAirJumpCount)
        {
            curJumpCount++;
            animControll.Jump();
        }
    }

    protected override void Land()
    {
        base.Land();
        float fallDistance = Mathf.Abs(transform.position.y - fallStartY);
        if (fallDistance == fallDistanceThreshold || lastVerticalVelocity > 0f)
            animControll.SetFallDistance(fallDistanceThreshold - 0.1f);
        else
            animControll.SetFallDistance(fallDistance);

        fallStartY = transform.position.y;
    }

    protected override void OnRotation(Vector3 desiredDirection)
    {
        if (targetEnemy != null)
        {
            desiredDirection = targetEnemy.transform.position - transform.position;
        }

        desiredDirection = Vector3.ProjectOnPlane(desiredDirection, Vector3.up);
        if (desiredDirection.sqrMagnitude < 0.0001f)
        {
            return;
        }

        desiredDirection.Normalize();
        Vector3 flatForward = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
        bool isTurn = Vector3.Dot(flatForward, desiredDirection) < -0.9848f;
        float targetYaw = Mathf.Atan2(desiredDirection.x, desiredDirection.z) * Mathf.Rad2Deg;
        Vector3 currentEuler = transform.eulerAngles;
        //float yaw = targetEnemy != null ? targetYaw : Mathf.MoveTowardsAngle(currentEuler.y, targetYaw, turnSpeed * Time.deltaTime);
        float yaw = Mathf.MoveTowardsAngle(currentEuler.y, targetYaw, (targetEnemy == null ? turnSpeed : turnSpeed * 2f) * Time.deltaTime);
        transform.rotation = Quaternion.Euler(currentEuler.x, yaw, currentEuler.z);

        if (isTurn && animControll.CanTurn())
        {
            animControll.Turn();
        }
    }

    private void OnDisable()
    {
        EventMgr.Instance.Off<float>(ActorAction.ResetMoveThreshold, SetMoveThreshold);
        EventMgr.Instance.Off<float>(ActorAction.ResetRotationThreshold, SetRotationThreshold);
        EventMgr.Instance.Off<bool>(ActorAction.IgnoreMoveInput, SetIgnoreMoveInput);
        EventMgr.Instance.Off<bool>(ActorAction.IgnoreGravity, SetIgnoreGravity);
        EventMgr.Instance.Off("EnterIdle", Idle);
        //EventMgr.Instance.Off<int>(ActorAction.Attack, SetAttack);
    }


    private void RotateToAttackTarget()
    {
        GameDataProxy gameDataProxy = GameFacde.Instance.RetrieveProxy(DataModelNames.GAME_DATA) as GameDataProxy;
        targetEnemy = gameDataProxy.GameDataModel.targetEnemy;

        if (targetEnemy == null)
        {
            Collider[] enemys = Physics.OverlapSphere(
                transform.position + Vector3.up,
                 attackAdsorptionRadius,
                  LayerMgr.Instance.enemyLayer,
                  QueryTriggerInteraction.Collide
                  );

            float minDistance = float.MaxValue;
            foreach (Collider enemy in enemys)
            {
                ActorInfoBase enemyBase = enemy.GetComponent<ActorInfoBase>();
                if (enemyBase == null
                ||
                !enemyBase.CompareTag("Enemy")
                // ||
                // !enemyBase.actorInfoModel.isAlive
                ||
                Mathf.Abs(enemyBase.transform.position.y - transform.position.y) > attackAdsorptionRadius / 2
                )
                {
                    continue;
                }
                float distance = Vector3.Distance(transform.position, enemyBase.transform.position);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    targetEnemy = enemyBase;
                }
            }
        }


    }
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.CompareTag("Enemy"))
        {
            Vector3 moveOffset = transform.position - hit.transform.position;
            moveOffset.y = 0f;

            this.MoveOffset(moveOffset.normalized * walkSpeed);
        }
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, checkRadius);

        // if (katanaInfo.leftFoot != null)
        // {
        //     Gizmos.DrawWireSphere(katanaInfo.leftFoot.position, checkRadius);
        // }
        // if (katanaInfo.rightFoot != null)
        // {
        //     Gizmos.DrawWireSphere(katanaInfo.rightFoot.position, checkRadius);
        // }

        //wGizmos.DrawWireSphere(transform.position + Vector3.up, attackAdsorptionRadius);

    }



    public override void EnterControll()
    {
        onControll = true;
    }

    public override void ExitControll()
    {
        onControll = false;
    }

    public override void Defend()
    {

    }

    public override void SkillAttack()
    {
        animControll.Skill(skillCount + 1);
    }

    public override void UltimateSkillAttack()
    {
        animControll.UltimateSkill();
    }

    public void Idle()
    {
        this.targetEnemy = null;
    }
}
