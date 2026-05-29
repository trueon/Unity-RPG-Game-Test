using UnityEngine;

public class Player_JumpState : Player_AirState
{
    public Player_JumpState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        stateTimer = player.jumpTimer;
    }

    public override void Update()
    {
        base.Update();

        if (input.Player.Jump.IsInProgress() && stateTimer > 0)
            player.SetVelocity(rb.linearVelocityX, player.jumpForce);
        else if (input.Player.Jump.WasReleasedThisFrame())
            player.SetVelocity(rb.linearVelocityX, /*player.jumpForce * 0.3f*/ 0);

        // if the second condition is not placed, the player will transfer between fall and jump attack states within the same frame, leading to a bug
        if (rb.linearVelocityY < 0 && stateMachine.currentState != player.jumpAttackState)
            stateMachine.ChangeState(player.fallState);
    }
}
