using Godot;
using System;
using System.Collections.Generic;

public partial class PlanetHealthBar : Node2D, IDamageable
{
    [Export]
    TextureProgressBar progressBar;

    [Export]
    public float totalHealth = 10;

    public override void _Ready()
    {
        base._Ready();
        //totalHealth = 10;
        //Initial Angle: 342.3
        //Min Value = 24
    }

    public void deathAction()
    {
        //Game Over
        throw new NotImplementedException();
    }

    public void TakeDamage(WeaponBase source, float damageValue, float remainingHealth, List<DamageType> sourceTypes)
    {
        float scaledProgress = ScaleProgress(remainingHealth,0,totalHealth,0,100);
        progressBar.Value = 100 - scaledProgress;
    }

    public static float ScaleProgress(float number, float inMin, float inMax, float outMin, float outMax) {
        // if you need an integer value use Math.floor or Math.ceil here
        return (number - inMin) / (inMax - inMin) * (outMax - outMin) + outMin;
    }

}
