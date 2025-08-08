using Godot;
using System;

public partial class Player : CharacterBody2D
{
    public float Speed { get; set; }
    public Vector2 Direction { get; set; }

    private AnimationNodeStateMachinePlayback animationStateMachinePlayback;
    private AnimationTree animationTree;
    public override void _Ready()
    {
        base._Ready();

        this.animationTree = this.GetNode<AnimationTree>("AnimationTree");
        this.animationStateMachinePlayback = (AnimationNodeStateMachinePlayback)this.animationTree.Get("parameters/StateMachine/playback");
    }
    public override void _Process(double delta)
    {
        base._Process(delta);
    }

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
        this.Velocity = this.Direction * this.Speed;
        this.MoveAndSlide();

    }
    public void SetSpeed(float newSpeed)
    {
        this.Speed = newSpeed;
    }
    public void UpdateDirection(Vector2 newDirection)
    {
        this.Direction = newDirection;

        this.animationTree.Set("parameters/StateMachine/Idle/blend_position", newDirection);
        this.animationTree.Set("parameters/StateMachine/Move/blend_position", newDirection);
        // this.animationTree.Set("parameters/AnimationNodeStateMachine/Chopping/blend_position", direction);
        // this.animationTree.Set("parameters/AnimationNodeStateMachine/Tilling/blend_position", direction);
        // this.animationTree.Set("parameters/AnimationNodeStateMachine/Watering/blend_position", direction);
    }
    public void UpdateAnimation(StringName animationName, float timeScale = 1.0f)
    {
        this.animationStateMachinePlayback.Travel(animationName);
        this.animationTree.Set("parameters/TimeScale/scale", timeScale);
    }

}
