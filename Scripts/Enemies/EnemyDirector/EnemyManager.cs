using Godot;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

public partial class EnemyManager : Node2D
{
    [Export]
    EnemyDirector[] directors;

    List<EnemyDirector> directorList;

    EnemyDirector currentDirector;

    EnemyDirector nextDirector;

    public override void _Ready()
    {
        base._Ready();
        directorList = new List<EnemyDirector>(directors);

        foreach (EnemyDirector item in directorList)
        {
            item.ProcessMode = ProcessModeEnum.Disabled;
        }

        directorList.First().ProcessMode = ProcessModeEnum.Always;

        currentDirector = directors[0];

        directorList.RemoveAt(0);

        if(directorList.Any())
        {
            nextDirector = directorList.First();
        }

        GD.Print($"Current Director: {currentDirector.Name}");
    }

    public override void _Process(double delta)
    {
        base._Process(delta);

        if(nextDirector != null)
        {
            if(NextDirectorReady())
            {
                SwapDirectors();
            }
        }

    }

    public bool NextDirectorReady()
    {
        if(nextDirector.minimumRound <= currentDirector.WavesSpawned)
        {
            return true;
        }

        return false;
    }

    public void SwapDirectors()
    {
        GD.Print($"Swapped Directors from {currentDirector.Name} to {nextDirector.Name}");

        nextDirector.credits = currentDirector.credits;

        nextDirector.enemiesOnScreen = currentDirector.enemiesOnScreen;

        nextDirector.WavesSpawned = currentDirector.WavesSpawned;

        nextDirector.currentTimeBetweenWaves = currentDirector.currentTimeBetweenWaves;

        currentDirector.ProcessMode = ProcessModeEnum.Disabled;
        currentDirector.QueueFree();

        currentDirector = nextDirector;
        nextDirector.ProcessMode = ProcessModeEnum.Always;

        directorList.Remove(nextDirector);

        if(directorList.Any())
        {
            nextDirector = directorList.First();
        } else
        {
            nextDirector = null;
        }
    }


}
