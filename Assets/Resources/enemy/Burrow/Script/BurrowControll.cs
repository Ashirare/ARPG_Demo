using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class BurrowControll : EnemyControllBase
{
    public BurrowInfo burrowInfo;
    public BurrowAnimControll animController;
    private NavMeshAgent navMeshAgent;
    private Animator animator;


    protected override void Start()
    {
        base.Start();
        navMeshAgent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        burrowInfo = GetComponent<BurrowInfo>();
        animController = new BurrowAnimControll(animator);
        burrowInfo.onTakeDamage.AddListener(TakeDamage);
        burrowInfo.onTakeHitForce.AddListener(TakeHitForce);
        navMeshAgent.updateRotation = false;
        navMeshAgent.updatePosition = false;
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        
    }

    public void TakeDamage(DamageResult damageResult)
    {
        animController.TakeDamage();

    }

    public void TakeHitForce(HitForceInfo hitInfo)
    {
        forceOffset = hitInfo.force;
        forceDuration = hitInfo.duration;
        ignoreGravity = hitInfo.ignoreGravity;
        if (hitInfo.restVelocityY)
        {
            verticalVelocity = 0f;
        }
    }



}
