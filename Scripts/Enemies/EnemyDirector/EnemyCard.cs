using Godot;
using System;

[GlobalClass]
public partial class EnemyCard : Resource
{
    [Export]
    public PackedScene ShipScene;

    [Export]
    public float Weight; //Chance of spawning

    [Export]
    public float Cost; //How much it costs to spawn once spawned

    //Spawn Condition?
    public Boolean IsActive = false;

    [Export]
    public EnemyCard[] EliteUnits;

    public float getInvertedWeight()
    {
        return 1f / Weight;
    }
}
