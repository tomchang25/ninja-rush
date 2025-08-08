using Godot;
using System;

[GlobalClass]
public partial class PlayerStateStat : Resource
{
    [Export]
    public float Speed { get; set; }

    [Export]
    public StringName AnimationName { get; set; }
}

