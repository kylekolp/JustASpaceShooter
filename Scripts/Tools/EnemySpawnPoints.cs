using Godot;
using System;
using System.Drawing;

[Tool]
[GlobalClass]
public partial class EnemySpawnPoints : Path2D
{
    [Export]
    bool run = false;

    [Export]
    public int SIZE = 100;

    [Export]
    public int NUM_POINTS = 36;

    int angleMax = 360;

    public float SeperationDegrees;

    public override void _Ready()
    {
        DrawPoints();

        SeperationDegrees = 360 / NUM_POINTS;
    }

    public int DegreesToPointIndex(float degrees)
    {
        if(degrees > angleMax)
        {
            throw new Exception("Degrees are outside the bounds of the spawner.");
        }

        return (int)(degrees / SeperationDegrees);
    }

    public Vector2 GetPositionFromDegrees(float degrees)
    {
        int pointPosition = DegreesToPointIndex(degrees);

        return Curve.GetPointPosition(pointPosition);
    }

    public Vector2 GetPositionFromPointIndex(int index)
    {

        return Curve.GetPointPosition(index);
    }

    public bool isDegreesValid(float degrees)
    {
        return degrees % SeperationDegrees == 0;
    }

    public void DrawPoints()
    {
        Curve = new Curve2D();

        for(int i = 0; i < NUM_POINTS; i++)
        {
            double newAngle = angleMax / NUM_POINTS * i;
            float newAngleRad = (float)Mathf.DegToRad(newAngle);
            Curve.AddPoint(new Vector2(0, -SIZE).Rotated(newAngleRad));
        }

        Curve.AddPoint(new Vector2(0, -SIZE));
    }

    public override void _Process(double delta)
    {
        base._Process(delta);

        if(run)
        {
            DrawPoints();
            run = false;
        }
    }



}
