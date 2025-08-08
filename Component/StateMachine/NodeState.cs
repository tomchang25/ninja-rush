using Godot;
using System;

public abstract partial class NodeState : Node
{

    [Signal]
    public delegate void StateTransitionedEventHandler(NodeState fromNodeState, StringName nextNodeStateType);

    public virtual Resource Stat { get; set; }
    public virtual Node Entity { get; protected set; }

    public virtual void OnProcess(double delta) { }
    public virtual void OnPhysicsProcess(double delta) { }

    // Using if / else if / else to prevent multiple transitions
    public virtual void OnNextTransition() { }
    public virtual void OnEnter() { }
    public virtual void OnExit() { }
}
