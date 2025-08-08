using Godot;
using System;
using Godot.Collections;

public partial class NodeStateMachine : Node
{
    [Export]
    public NodeState InitialNodeState { get; set; }

    private Dictionary<StringName, NodeState> nodeStates = [];
    private NodeState currentNodeState;

    public override void _Ready()
    {

        foreach (Node child in this.GetChildren())
        {
            if (child is NodeState nodeState)
            {
                if (this.nodeStates.ContainsKey(nodeState.Name))
                {
                    GD.PushError("Duplicate node state name: " + nodeState.Name);
                }

                this.nodeStates[nodeState.Name] = nodeState;
                nodeState.Connect("StateTransitioned", new Callable(this, nameof(TransitionTo)));
            }
        }

        if (this.InitialNodeState != null)
        {
            this.CallDeferred("Init");
        }

    }

    private void Init()
    {
        this.InitialNodeState.OnEnter();
        this.currentNodeState = this.InitialNodeState;
    }

    public override void _Process(double delta)
    {
        if (this.currentNodeState != null)
        {
            this.currentNodeState.OnProcess(delta);
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        if (this.currentNodeState != null)
        {
            this.currentNodeState.OnPhysicsProcess(delta);
            this.currentNodeState.OnNextTransition();
        }
    }

    private void TransitionTo(NodeState fromNodeState, StringName nextNodeStateType)
    {
        if (!this.nodeStates.TryGetValue(nextNodeStateType, out NodeState nextNodeState))
        {
            GD.PushError("Node state not found: " + nextNodeStateType);
            return;
        }

        if (fromNodeState != this.currentNodeState)
        {
            GD.PushError("Unmatched node state transition: " + fromNodeState.Name + " -> " + nextNodeState.Name + " (expected: " + this.currentNodeState.Name + ")");
            return;
        }


        if (this.currentNodeState == nextNodeState)
        {
            return;
        }

        GD.Print("Transitioning from " + this.currentNodeState.Name + " to " + nextNodeState.Name);

        this.currentNodeState.OnExit();
        nextNodeState.OnEnter();

        this.currentNodeState = nextNodeState;

    }
}
