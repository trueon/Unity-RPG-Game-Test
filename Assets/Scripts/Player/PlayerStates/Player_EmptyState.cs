using UnityEngine;

public class Player_EmptyState : PlayerState
{
    public Player_EmptyState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Update()
    {
        base.Update();

        stateMachine.ChangeState(player.basicAttackState);
    }
}
