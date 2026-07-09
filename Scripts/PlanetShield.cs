using Godot;
using System;
using System.Collections.Generic;

public partial class PlanetShield : Area2D, IDamageable
{
	[Export]
	TextureProgressBar shieldBar;

	[Export]
	CollisionShape2D collisionShape;

	[Export]
	DamagableComponent damageNode;

	[Export]
	public Timer shieldRefreshTimer { get; set;}

	[Export]
	public float shieldRefreshDelay = 20;

	public bool isShieldOnCooldown => (collisionShape.Disabled);

	private double timeSinceLastDamage = 0;
	
	[Export]
	public double regenDuration = 48;

	private int totalHealth;

	private bool isPlayerInArea = false;

	private double healthRegenPerSecond = 0;
	private double healthGained = 0;
	private double shieldBarDistance = 0;

	public override void _Ready()
	{
		base._Ready();
		totalHealth = damageNode.health;

		shieldBarDistance = (shieldBar.MaxValue - shieldBar.MinValue);

		healthRegenPerSecond = ((double)totalHealth / regenDuration);
	}

    public override void _PhysicsProcess(double delta)
    {
		if(isPlayerInArea && damageNode.health < totalHealth && !isShieldOnCooldown)
		{
			RegenShield(delta);
		}

    }

	public void _on_player_regen_area_area_entered(Area2D area)
	{
		var groups = area.GetGroups();

		if(groups.Contains("Player"))
		{
			isPlayerInArea = true;
			
			Player playerNode = area.GetParent<Player>();
			playerNode.IsInRegenArea = true;
		}
	}

	public void _on_player_regen_area_area_exited(Area2D area)
	{
		var groups = area.GetGroups();

		if(groups.Contains("Player"))
		{
			isPlayerInArea = false;
			Player playerNode = area.GetParent<Player>();
			playerNode.IsInRegenArea = false;
			healthGained = 0;
		}
	}

	public void RegenShield(double delta)
	{

		healthGained += (healthRegenPerSecond * delta);

		if(healthGained > 1)
		{
			int roundedHealth = (int)Math.Floor(healthGained);
			damageNode.health += roundedHealth;

			shieldBar.Value = (double)damageNode.health / totalHealth * 100;

			healthGained -= roundedHealth;

			if(damageNode.health > totalHealth)
			{
				damageNode.health = totalHealth;
				shieldBar.Value = shieldBar.MaxValue;
				healthGained = 0;
			}
		}
	}

	public void _on_shield_refresh_timer_timeout()
	{
			//Animate Shield re enabling
			collisionShape.Disabled = false;
			shieldBar.Visible = true;
			damageNode.health = totalHealth;
			shieldBar.Value = 100;
	}

	public void InterruptRegen()
	{
		shieldRefreshTimer.Stop();
		shieldRefreshTimer.Start(shieldRefreshDelay);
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

	public void deathAction()
	{
			//Animate Shield disabling
			collisionShape.SetDeferred("disabled", true);
			shieldBar.Visible = false;

			shieldRefreshTimer.Start(shieldRefreshDelay);
	}

	public void TakeDamage(WeaponBase source, float damageValue, float remainingHealth, List<DamageType> sourceTypes)
	{
		
		if(remainingHealth <= 0)
		{
			return;
		}

		timeSinceLastDamage = 0;

		shieldBar.Value = remainingHealth / totalHealth * 100;
	}

}
