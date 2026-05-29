using System.Threading;
using Unity.VisualScripting;
using UnityEngine;

public class Player_WallJumpState : Player_AirState
{
    public Player_WallJumpState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        input.Player.Movement.Disable();
        player.SetVelocity(player.wallJumpForce.x * -player.facingDirection, player.jumpForce);
        stateTimer = player.wallJumpTimer;
    }
    
    public override void Update()
    {
        base.Update();
       
        if (stateTimer + Mathf.Abs(player.wallJumpTimer - player.jumpTimer) > 0)
        {
            if (input.Player.Jump.IsInProgress())
                player.SetVelocity(rb.linearVelocityX, player.jumpForce);
            else if (input.Player.Jump.WasReleasedThisFrame())
                player.SetVelocity(rb.linearVelocityX, player.jumpForce * 0.3f);
        } 

        if (stateTimer < 0)
            input.Player.Movement.Enable();

        if (rb.linearVelocity.y < 0)
            stateMachine.ChangeState(player.fallState);

        if (player.isWallDetected)
            stateMachine.ChangeState(player.wallSlideState);
    }
}
