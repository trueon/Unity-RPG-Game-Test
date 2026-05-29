using UnityEngine;

public class Player_FallState : Player_AirState
{
    public Player_FallState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Update()
    {
        base.Update();

        if (player.isGrounded && player.moveInput.x != 0)
            stateMachine.ChangeState(player.moveState);
        else if (player.isGrounded && player.moveInput.x == 0)
            stateMachine.ChangeState(player.idleState);

        if (player.isWallDetected)
            stateMachine.ChangeState(player.wallSlideState);
    }
}
