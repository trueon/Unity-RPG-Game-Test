using UnityEditor.Rendering;
using UnityEngine;

public class Enemy_BattleState : EnemyState
{
    private Transform player;
    private float lastTimeWasInBattle;

    public Enemy_BattleState(Enemy enemy, StateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        UpdateBattleTimer(); 

        // ??= means if player is not null, then assign player to enemy.GetPlayerReference();
        // similar to targetHealth?.method(), just that you need 2 ? this time
        player ??= enemy.GetPlayerReference();

    }
    public override void Update()
    {
        base.Update();



        if (enemy.PlayerDetected())
            UpdateBattleTimer();

        if (BattleTimeIsOver() || DistanceToPlayerY() > enemy.endBattleDistanceY)
            stateMachine.ChangeState(enemy.idleState);

        if (enemy.isWallDetected)
            stateMachine.ChangeState(enemy.idleState);

        if (WithinAttackRange() && enemy.PlayerDetected())
            stateMachine.ChangeState(enemy.attackState);
        else
            enemy.SetVelocity(enemy.battleMoveSpeed * DirectionToPlayer(), rb.linearVelocityY);

        if (ShouldRetreat() && DistanceToPlayerY() < enemy.maxYDistanceDeviation)
        {
            rb.linearVelocity = new Vector2(enemy.retreatVelocity.x * -DirectionToPlayer(), enemy.retreatVelocity.y);
            enemy.HandleFlip(DirectionToPlayer());
        }

    }

    private void UpdateBattleTimer() => lastTimeWasInBattle = Time.time;

    private bool BattleTimeIsOver() => Time.time > lastTimeWasInBattle + enemy.battleTimeDuration;

    private bool WithinAttackRange() => DistanceToPlayerX() < enemy.attackDistance;

    private bool ShouldRetreat() => DistanceToPlayerX() < enemy.minRetreatDistance;

    private float DistanceToPlayerX()
    {
        if (player == null)
            return float.MaxValue;

        return Mathf.Abs(player.position.x - enemy.transform.position.x);
    }

    private float DistanceToPlayerY()
    {
        if (player == null)
            return float.MaxValue;

        return Mathf.Abs(player.position.y - enemy.transform.position.y);
    }

    private int DirectionToPlayer()
    {
        if (player == null)
            return 0;

        return player.position.x > enemy.transform.position.x ? 1 : -1;
    }
}
