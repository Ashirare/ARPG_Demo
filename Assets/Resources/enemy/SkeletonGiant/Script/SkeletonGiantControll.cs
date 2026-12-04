using System.Collections;
using System.Collections.Generic;
using UnityEngine;
// public SkeletonGiant

public class SkeletonGiantControll : EnemyControllerBase
{
    public SkeletonGiant skeletonGiant;
    public SkeletonGiantAnimControll animController;

    public List<int> attackList = new List<int>();

    protected override void Start()
    {
        animController = new SkeletonGiantAnimControll(GetComponent<Animator>());
        skeletonGiant = GetComponent<SkeletonGiant>();
        enemyInstanceId = skeletonGiant.actorInstanceId;
        base.Start();
        fsm.SetState(EnemyState.Idle);
        this.attackList.AddRange(new int[] { 1, 2, 3, 4 });
    }

    protected override void Update()
    {
        base.Update();
        if (moveType == 0)
        {
            this.animController.SetMoveType(moveType);
        }
        else
        {
            this.animController.SetMoveTypeDuration(moveType);
        }

    }
    protected override void OnInitFSM()
    {
        ScenePointProxy scenePointProxy = GameFacde.Instance.RetrieveProxy(DataModelNames.SCENE_POINT_PROXY) as ScenePointProxy;
        EnemyInstanceProxy enemyInstanceProxy = GameFacde.Instance.RetrieveProxy(DataModelNames.ENEMY_INSTANCE_PROXY) as EnemyInstanceProxy;
        List<uint> pointId = enemyInstanceProxy.GetPoints(enemyInstanceId);
        List<Vector3> points = new List<Vector3>();
        foreach (uint id in pointId)
        {
            points.Add(scenePointProxy.GetSpawnPoint(id).transform.position);
        }

        if (pointId.Count > 0)
        {
            EnemyPatrol patrol = new EnemyPatrol(points);
            fsm.AddState(patrol);
        }

        EnemyIdle idle = new EnemyIdle(3);
        fsm.AddState(idle);
    }
    public override void MoveTo(Vector3 targetPosition, float speed = 1f)
    {
        base.MoveTo(targetPosition, speed);
    }



    public override void SearchInPlace()
    {
        base.SearchInPlace();
        this.SetMoveType(0);

    }

    public override void Attack()
    {
        this.NormalAttack();
    }

    public void NormalAttack()
    {
        int swapIndex = Random.Range(1, attackList.Count);
        int firstAttack = attackList[0];
        attackList[0] = attackList[swapIndex];
        attackList[swapIndex] = firstAttack;

        animController.Attack(attackList[0]);
    }
}
