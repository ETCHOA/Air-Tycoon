using Godot;
using System;

public partial class Main : Node2D
{
    private PackedScene MapScene = GD.Load<PackedScene>("res://main/map/map.tscn");
    public override void _Ready()
    {
        var map = MapScene.Instantiate<Map>();
        AddChild(map);
    }
}
