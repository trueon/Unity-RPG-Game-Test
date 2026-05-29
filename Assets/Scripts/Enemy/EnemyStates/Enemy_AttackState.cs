using UnityEngine;

public class Enemy_AttackState : EnemyState
{
    public Enemy_AttackState(Enemy enemy, StateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {
    }

    // syncs the attack speed based on the enemy's stats given any debuffs are applied
    public override void Enter()
    {
        base.Enter();
        SyncAttackSpeed();
    }

    // if the enemy attacks, the trigger is called and the enemy moves back into the battle state
    public override void Update()
    {
        base.Update();

        if (triggerCalled)
            stateMachine.ChangeState(enemy.battleState);
    }
}
