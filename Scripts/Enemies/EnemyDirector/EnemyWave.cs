using Godot;
using System;
using System.Collections.Generic;

public partial class EnemyWave : Node
{
    public List<EnemySpawnPosition> SpawnPositions {get; set;} //List of enemies and where they are spawning

    public List<float> ListOfDegrees {get; set;}

    public List<float> UnusedDegreePositions {get; set;}

    public int numberOfPoints = 0;

    public int SeperationDegrees {get; set;} //How many degrees between each spawn point

    public bool HasAtLeastOneEnemy = false;

    private Random randomGen;

    public EnemyWave(int seperationDeg)
    {
        SeperationDegrees = seperationDeg;
        SpawnPositions = new List<EnemySpawnPosition>();
        ListOfDegrees = new List<float>();
        UnusedDegreePositions = new List<float>();

        GenerateSpawnPositions();

        randomGen = new Random();
    }

    public EnemyWave(int seperationDeg, List<EnemySpawnPosition> enemyList)
    {
        SeperationDegrees = seperationDeg;
        SpawnPositions = enemyList;

        if(enemyList.Count > 0)
        {
            HasAtLeastOneEnemy = true;
        }
    }

    public void GenerateSpawnPositions()
    {
        numberOfPoints = 360 / SeperationDegrees;

        for(int i = 0; i < numberOfPoints; i++)
        {
            float newAngle = 360 / numberOfPoints * i;

            ListOfDegrees.Add(newAngle);
            UnusedDegreePositions.Add(newAngle);
            
            SpawnPositions.Add(new EnemySpawnPosition(newAngle));
        }
    }

    public void AddEnemyToWave(EnemyCard enemy, float degrees)
    {
        bool foundDegrees = false;

        for(int i = 0; i < SpawnPositions.Count; i++)
        {

            if(SpawnPositions[i].PositionDegrees == degrees)
            {
                SpawnPositions[i].EnemyToSpawn = enemy;
                UnusedDegreePositions.Remove(degrees);
                foundDegrees = true;
                HasAtLeastOneEnemy = true;
                break;
            }
        }

        if(!foundDegrees)
        {
            throw new Exception("Error Position not found in wave.");
        }
    }

    public int GetRandomUnusedPositionDegrees()
    {
        int randomDegrees = randomGen.Next(0,UnusedDegreePositions.Count-1);

        return (int)UnusedDegreePositions[randomDegrees];
    }
}