using Godot;
using System;

public partial class WalkPlayerState : PlayerState
{
    public override void OnPhysicsProcess(double delta)
    {
        Vector2 direction = InputManager.MovementInput();
        if (direction != Vector2.Zero)
        {
            this.Entity.UpdateDirection(direction);
        }

    }
    public override void OnNextTransition()
    {
        if (!InputManager.IsMovementInput())
        {
            this.EmitSignal("StateTransitioned", this, PlayerStateType.Idle);
        }
        if (InputManager.IsSprintInput())
        {
            this.EmitSignal("StateTransitioned", this, PlayerStateType.Sprint);
        }
        else
        {
            return;
        }
    }
    public override void OnEnter()
    {
        this.Entity.SetSpeed(this.Stat.Speed);
        this.Entity.UpdateAnimation(this.Stat.AnimationName);
    }
    public override void OnExit() { }


}
