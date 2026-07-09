using Godot;
using System;

//Draws the player orbit at its given radius away from the planet
public partial class Orbit : Node2D
{
    [Export]
    Player player;

    Vector2 rotationPoint;

    [Export]
    float width = 0.25f;

    [Export]
    int pointCount = 90;

    [Export]
    Color orbitColor = Color.FromHsv(217,0,100,0.5f);

    bool antialiased = true;

    public override void _Ready()
    {
    }

    public override void _Process(double delta)
    {
        QueueRedraw();
    }

    public override void _Draw()
    {
        DrawArc(rotationPoint,player.radius,0,360,pointCount,orbitColor,width,antialiased);
    }


}
