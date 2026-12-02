using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZeroUltimateSkillHitBox
{
    public uint actId;
    public ActorInfoBase owner;
    public Vector3 startPos;
    private float radius = 0.5f;
    private float intervalTime = 0.5f;
    private int repeatCount = 5;


    public void Init(uint actId, ActorInfoBase owner, Vector3 startPos, float radius, float intervalTime, int repeatCount)
    {
        this.actId = actId;
        this.owner = owner;
        this.radius = radius;
        this.intervalTime = intervalTime;
        this.repeatCount = repeatCount;

        this.startPos = startPos;
    }


    public void StartAttack()
    {
        ScheduleMgr.Instance.StartTime(
            0,
            null,
             false,
              intervalTime,
              OnceAttack
              , repeatCount);
    }



    public void OnceAttack()
    {

        Collider[] colliders = Physics.OverlapSphere(startPos, radius, LayerMgr.Instance.enemyLayer);

        for (int i = 0; i < colliders.Length; i++)
        {
            Collider collider = colliders[i];
            if (startPos.y - collider.transform.position.y > this.radius * 0.3f)
            {
                continue;
            }
            Debug.Log("OnceAttack " + collider.name);
            if (collider.CompareTag("Enemy"))
            {
                ActorInfoBase enemy = collider.GetComponent<ActorInfoBase>();
                enemy.HitOnTarget(actId, owner, false);
            }
        }
    }


}
