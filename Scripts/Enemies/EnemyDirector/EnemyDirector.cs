using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class EnemyDirector : Node2D
{
    [Export]
    public Timer enemySpawnTimer; //

    [Export]
    int HeavyWaveCount = 10; //How many waves in between Heavy Waves.

    private int CurrentHeavyWaveCount; // Every "this" waves spawn a heavy wave

    public double credits = 0;

    [Export]
    public double creditsReceivedPerWave = 4;

    [Export]
    public double creditMultPerWave = .4;

    [Export]
    public double creditMultPerHeavyWave = .3;

    private bool IsEndOfLevel = false; //If true the spawner will sleep

    [Export]
    Node2D attackPoint;

    [Export]
    EnemyCard[] allCards;

    [Export]
    EnemySpawner spawner;

    [Export]
    int tooCheapMult = 10;

    [Export]
    int maxEnemiesOnScreen = 100; // To Do currently not tracking when enemies spawn/die

    public int enemiesOnScreen = 0; 

    public int WavesSpawned = 0;

    [Export]
    public float timeBetweenWavesInit = 6;

    [Export]
    public float timeBetweenWavesMult = .06f;

    [Export]
    public float timeBetweenWavesFail = 0.5f;

    public float currentTimeBetweenWaves = 10;

    List<EnemyCard> activeCards;
    List<EnemyCard> inactiveCards;

    List<EnemyCard> highestLevelElites;

    //Spawn Condition(s)
    [Export]
    public int minimumRound = -1;

    bool runOnce = false;

    private double TimeElapsedSinceLastWave = 0;

    public EnemyDirector()
    {
        enemySpawnTimer = new Timer();
        enemySpawnTimer.OneShot = true;

        activeCards = new List<EnemyCard>();
        inactiveCards = new List<EnemyCard>();
    }

    public override void _Ready()
    {
        base._Ready();
        inactiveCards.AddRange(allCards);
        spawner.attackPoint = attackPoint;

        CurrentHeavyWaveCount = HeavyWaveCount;

        highestLevelElites = GenerateElites();

        currentTimeBetweenWaves = timeBetweenWavesInit;

        TimeElapsedSinceLastWave = currentTimeBetweenWaves;
        enemySpawnTimer.Start(4);
    }


    public override void _Process(double delta)
    {
        // if(enemySpawnTimer.IsStopped())
        // {
        //     //runOnce = false;
        //     ReceiveCredits(TimeElapsedSinceLastWave);

        //     UpdateCardPools();

        //     if(CanSpawnWave())
        //     {
        //         CreateWave();
        //     } else
        //     {
        //         FailSpawningWave();
        //     }
        // }
    }

    public void _on_enemy_spawn_timer_timeout()
    {
        //runOnce = false;
        ReceiveCredits(TimeElapsedSinceLastWave);

        UpdateCardPools();

        if(CanSpawnWave())
        {
            CreateWave();
        } else
        {
            FailSpawningWave();
        }
    }

    public void ReceiveCredits(double timeElapsed)
    {
        // If heavy wave receive a lot of credits
        // If a regular wave receive normal amount of credits

        if(CurrentHeavyWaveCount == 0)
        {
            CurrentHeavyWaveCount = HeavyWaveCount;
            credits += creditsReceivedPerWave + (creditMultPerWave * creditMultPerHeavyWave * WavesSpawned);
        } else
        {
            credits += creditsReceivedPerWave + (creditMultPerWave * WavesSpawned);
        }

        //GD.Print("New Credits: " + credits.ToString());
    }

    public void UpdateCardPools()
    {
        //Iterate through inactive cards and move any valid ones to active
        //Iterate through active cards and move any invalid ones to inactive
        foreach(EnemyCard card in allCards)
        {
            bool wasActive = card.IsActive;

            card.IsActive = isCardActive(card);

            if(wasActive != card.IsActive)
            {
                
                if(wasActive)
                {
                    activeCards.Remove(card);
                    inactiveCards.Add(card);
                } else
                {
                    inactiveCards.Remove(card);
                    activeCards.Add(card);
                }

            }
        }

        activeCards = activeCards.OrderBy(x => x.Weight).ToList();
    }

    public List<EnemyCard> GenerateElites()
    {
        highestLevelElites = new List<EnemyCard>();

        foreach(EnemyCard card in allCards)
        {
            if(card.EliteUnits.Length > 0)
            {
                highestLevelElites.Add(card.EliteUnits[card.EliteUnits.Length-1]);
            }
        }

        return highestLevelElites;
    }

    public bool isCardActive(EnemyCard card)
    {
        bool isActive = true;

        if(credits < card.Cost) // Too Expensive
        {
            return false;
        }

        if(credits / card.Cost >= tooCheapMult) //Too Cheap.
        {
            if(!highestLevelElites.Contains(card)) // If its the highest level elite though ignore this.
            {
                return false;   
            }
        }

        return isActive;
    }

    // Attempt to spawn a wave
    /*
        If IsEndOfLevel is true sleep
        If the max enemies on screen hasnt been reached (Check via spawner)
        The spawn area is clear (Check via spawner)
        There is at least 1 enemy in the active list (It can afford enemies)
    */
    public bool CanSpawnWave()
    {
        bool canSpawnWave = true;

        if(!spawner.IsSpawnAreaClear()) //Is the spawn area clear of enemies
        {
            canSpawnWave = false;
        }

        if(activeCards.Count == 0) // Can any enemies be selected
        {
            canSpawnWave = false;
        }

        if(enemiesOnScreen >= maxEnemiesOnScreen)
        {
            canSpawnWave = false;
        }

        return canSpawnWave;
    }

    public void CreateWave()
    {
        //If Success
        /*
            Create a CurrentWave is none exists
            Call PopulateWaveUnits()
        */

        EnemyWave wave = new EnemyWave((int)spawner.SeperationDegrees());

        while(activeCards.Count > 0)
        {
            EnemyLottery lottery = new EnemyLottery(activeCards);
            EnemyCard selectedCard = lottery.PullNextItem();

            float randomPositionDegrees = wave.GetRandomUnusedPositionDegrees();

            wave.AddEnemyToWave(selectedCard,randomPositionDegrees);
            credits -= selectedCard.Cost;

            UpdateCardPools();
        }

        if(wave.HasAtLeastOneEnemy)
        {
            spawner.SpawnWave(wave);
            SuccessfullySpawnedWave();
        } else
        {
            FailSpawningWave();
        }
    }

    public void SuccessfullySpawnedWave()
    {
        CurrentHeavyWaveCount -= 1;
        WavesSpawned += 1;

        currentTimeBetweenWaves -= timeBetweenWavesMult;

        TimeElapsedSinceLastWave = currentTimeBetweenWaves;
        enemySpawnTimer.Start(currentTimeBetweenWaves);

        GD.Print($"Wave Spawned: {WavesSpawned}");
    }

    public void FailSpawningWave()
    {
        TimeElapsedSinceLastWave = timeBetweenWavesFail;
        enemySpawnTimer.Start(timeBetweenWavesFail);
    }

    public void TestWave()
    {
        EnemyWave newWave = new EnemyWave((int)spawner.SeperationDegrees());

        int i = 60;

        newWave.AddEnemyToWave(allCards[0],i);
        i += (int)spawner.SeperationDegrees();

        newWave.AddEnemyToWave(allCards[0],i);
        i += (int)spawner.SeperationDegrees();

        newWave.AddEnemyToWave(allCards[1],i);
        i += (int)spawner.SeperationDegrees();

        newWave.AddEnemyToWave(allCards[1],i);
        i += (int)spawner.SeperationDegrees();

        spawner.SpawnWave(newWave);
    }

}
