using Godot;
using System;

public static class PlayerStateType
{
    public static readonly StringName Idle = new StringName("Idle");
    public static readonly StringName Walk = new StringName("Walk");
    public static readonly StringName Sprint = new StringName("Sprint");
}

public abstract partial class PlayerState : NodeState
{
    [Export]
    public new PlayerStateStat Stat { get; set; }

    protected new Player Entity { get; private set; }

    public override void _Ready()
    {
        base._Ready();
        if (this.Owner is not Player)
        {
            GD.PushError("Entity is not Player in PlayerState");
            return;
        }

        this.Entity = this.Owner as Player;
    }

}
