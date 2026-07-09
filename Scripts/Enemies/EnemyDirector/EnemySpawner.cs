using Godot;
using System;
using System.Collections.Generic;

public partial class EnemySpawner : Node2D
{
    [Export]
    EnemySpawnPoints SpawnPath;

    [Export]
    public Node2D attackPoint;

    [Export]
    Area2D LargerCollisionCircle;

    [Export]
    Area2D SmallerCollisionCircle;

    public override void _Ready()
    {
        base._Ready();
    }

    public override void _Process(double delta)
    {
        base._Process(delta);
    }

    public float SeperationDegrees()
    {
        return SpawnPath.SeperationDegrees;
    }

    // public void SpawnStuff()
    // {
    //     Random x = new Random();

    //     List<int> notUsedPoints = new List<int>(); 
    //     for(int i = 0; i < SpawnPath.NUM_POINTS; i ++)
    //     {
    //         notUsedPoints.Add(i);
    //     }


    //     for(int i = 0; i < 5; i++)
    //     {
    //         int randomPoint = x.Next(0,notUsedPoints.Count-1);
    //         int randomEnemy = x.Next(0,Enemies.Length-1);

    //         Vector2 randomPosition = SpawnPath.Curve.GetPointPosition(randomPoint);

    //         SpawnEnemy((EnemyType)randomEnemy,attackPoint,randomPosition);

    //         notUsedPoints.Remove(randomPoint);
    //     }
    // }   

    public void SpawnWave(EnemyWave wave)
    {
        if(wave.SeperationDegrees != SpawnPath.SeperationDegrees)
        {
            throw new Exception("Error Wave seperation degrees does not match Spawn Path.");
        }

        // int randomPoint = x.Next(0,notUsedPoints.Count-1);
        // int randomEnemy = x.Next(0,Enemies.Length-1);

        // Vector2 randomPosition = SpawnPath.Curve.GetPointPosition(randomPoint);

        // SpawnEnemy((EnemyType)randomEnemy,attackPoint,randomPosition);

        foreach(EnemySpawnPosition enemyItem in wave.SpawnPositions)
        {
            if(!SpawnPath.isDegreesValid(enemyItem.PositionDegrees))
            {
                throw new Exception("Error degrees for enemy spawn position invalid.");
            }

            if(enemyItem.EnemyToSpawn == null)
            {
                continue;
            }

            SpawnEnemy(enemyItem.EnemyToSpawn,attackPoint,SpawnPath.GetPositionFromDegrees(enemyItem.PositionDegrees));
        }
    }

    private EnemyBase SpawnEnemy(EnemyCard card, Node2D attackPoint, Vector2 spawnPosition)
    {
        EnemyBase newEnemy = card.ShipScene.Instantiate<EnemyBase>();

        newEnemy.attackPoint = attackPoint;

        newEnemy.GlobalPosition = spawnPosition;

        GetTree().CurrentScene.AddChild(newEnemy);

        return newEnemy;
    }

    public bool IsSpawnAreaClear()
    {
        var LargerCircleOverlappingAreas = LargerCollisionCircle.GetOverlappingAreas();
        int LargerCircleCount = LargerCircleOverlappingAreas.Count;

        var SmallerCircleOverlappingAreas = LargerCollisionCircle.GetOverlappingAreas();
        int SmallerCircleCount = SmallerCircleOverlappingAreas.Count;

        return LargerCircleCount == SmallerCircleCount;
    }

    public enum EnemyType
    {
        EnemyRange,
        EnemyMelee,
        EnemyLarge
    }

}
