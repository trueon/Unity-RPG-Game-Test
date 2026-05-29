using UnityEngine;
using UnityEngine.Rendering;

public class Player_WallSlideState : PlayerState
{
    public Player_WallSlideState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Update()
    {
        base.Update();

        HandleWallSlide();

        if (input.Player.Jump.WasPressedThisFrame())
            stateMachine.ChangeState(player.wallJumpState);

        if (!player.isWallDetected || player.moveInput.x == -player.facingDirection)
            stateMachine.ChangeState(player.fallState);

        if (player.isGrounded)
        {
            stateMachine.ChangeState(player.idleState);

            if (player.facingDirection != player.moveInput.x)
                player.Flip();
        }
    }

    private void HandleWallSlide()
    {
        if (player.moveInput.y < 0)
            player.SetVelocity(0, rb.linearVelocity.y);
        else
            player.SetVelocity(0, -player.wallSlideSpeed);
    }
}
