using UnityEngine;

public class Enemy_Archer : Enemy
{
    // unfinished archer class
    protected override void Awake()
    {
        base.Awake();

        idleState = new Enemy_IdleState(this, stateMachine, "idle");
    }
}
