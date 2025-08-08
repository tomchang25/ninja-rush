using Godot;
using System;

public partial class IdlePlayerState : PlayerState
{
    public override void OnProcess(double delta) { }
    public override void OnPhysicsProcess(double delta) { }
    public override void OnNextTransition()
    {
        base.OnNextTransition();

        if (InputManager.IsMovementInput())
        {
            this.EmitSignal("StateTransitioned", this, PlayerStateType.Walk);
        }
        else
        {
            return;
        }
    }
    public override void OnEnter()
    {
        base.OnEnter();

        this.Entity.SetSpeed(this.Stat.Speed);
        this.Entity.UpdateAnimation(this.Stat.AnimationName);
    }
    public override void OnExit() { }


}
