using Godot;
using System;
using System.Collections.Generic;

public partial class Planet : Area2D, IDamageable
{
    [Export]
    PlanetHealthBar planetBar;

    [Export]
    DamagableComponent damageNode;

    [Export]
    AnimationPlayer animPlayer;

    [Export]
    PlanetShield planetShield;

    public override void _Ready()
    {
        base._Ready();
        planetBar.totalHealth = damageNode.health;
    }


    public void deathAction()
    {
        planetBar.deathAction();
    }

    public void TakeDamage(WeaponBase source, float damageValue, float remainingHealth, List<DamageType> sourceTypes)
    {
        planetBar.TakeDamage(source,damageValue,remainingHealth,sourceTypes);
        animPlayer.Play("Damage");

        planetShield.InterruptRegen();
    }

    public void _on_planet_attack_range_body_entered(Node2D body)
    {

        var groups = body.GetGroups();

        if(!groups.Contains("Enemy"))
        {
            return;
        }

        EnemyBase enemy = (EnemyBase)body;

        enemy.StartCharge();

    }

    public void _on_body_entered(Node2D body)
    {
        var groups = body.GetGroups();

		if(!groups.Contains("Enemy"))
		{
			return;
		}

		EnemyBase enemy = (EnemyBase)body;

		List<DamageType> damageList = new List<DamageType>() { DamageType.EnemyCollision};

		damageNode.TakeDamage(null, enemy.collisionDamage,damageList);

		enemy.deathAction();
    }

}
