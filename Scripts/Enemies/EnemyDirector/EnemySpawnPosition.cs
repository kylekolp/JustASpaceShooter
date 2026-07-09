using Godot;
using System;

public partial class EnemySpawnPosition : Node
{
    public EnemyCard EnemyToSpawn {get; set;} // What enemy is spawning

    public float PositionDegrees {get; set;} // Where along the circle they will spawn

    public EnemySpawnPosition(float positionDeg)
    {
        PositionDegrees = positionDeg;
    }

    public EnemySpawnPosition(float positionDeg, EnemyCard enemy)
    {
        PositionDegrees = positionDeg;
        EnemyToSpawn = enemy;
    }
}
