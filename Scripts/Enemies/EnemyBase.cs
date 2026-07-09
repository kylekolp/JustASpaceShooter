using Godot;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Security.Cryptography.X509Certificates;
using static BulletBase;

public partial class EnemyBase : CharacterBody2D, IDamageable
{

	[Export]
	float movementSpeed = 10;
	float attackSpeed = 100;

	[Export]
	public float collisionDamage = 5;

	[Export]
	public bool canShoot = false;

	[Export]
	float chargeSpeed = .25f;

	[Export]
	public Node2D attackPoint; //What the ships are moving toward/attacking

	public EnemyMode mode = EnemyMode.Move;

	[Export]
	AnimationPlayer animPlayer;

	[Export]
	public bool CanMoveLeftRight = false;

	[Export]
	public PackedScene RotateNodeScene; //Just an empty node for this enemy to rotate around

	[Export]
	public float rotateMoveSpeed = 10;

	[Export]
	float snapToDegrees = 15;

	[Export]
	float radialSpeed = 3.5f;
	
	[Export]
	float radiusSpeedFactor = 50;

	private Node2D rotatingNode;

	private Tween rotationTween;

	private EnemyRotateDirection previousDirection;

	private int previousDirectionCount = 0;

	private int noMoveCount = 0;

	private Random randomNumberGen;

	[Export]
	public Timer RotateTimer;

	[Export]
	public float rotateCooldown = 2.5f;

	private Boolean IsEnemyTooClose = false;
	private int EnemiesTooClose = 0;

	[Export]
	public float Score = 0;

	public EnemyBase()
	{
	}

    public override void _Ready()
    {
        base._Ready();
		randomNumberGen = new Random();
		animPlayer.SpeedScale = chargeSpeed;
    }


	public virtual void Shoot()
	{
		
	}

	public virtual void Move(double delta)
	{
		if(IsEnemyTooClose) { return; } // Dont let enemies overlap

		Vector2 direction = Vector2.FromAngle(Rotation);
		Velocity = direction * movementSpeed;

		MoveAndSlide();
	}

	public virtual void Charge(double delta)
	{
		//Stop Moving and just play the animation
		//Maybe play a warning noise or something
	}

	public virtual void AttackTarget(double delta)
	{
		Vector2 direction = Vector2.FromAngle(Rotation);
		Velocity = direction * attackSpeed;

		MoveAndSlide();
	}

	public void MoveLeftOrRight(EnemyRotateDirection direction, double delta)
	{
		if(rotatingNode == null)
		{
			InstantiateRotatingNode();
			RotateTimer.Start(1);
			return;
		}

		float rotationDirection = 0;

		if(direction == EnemyRotateDirection.CounterClockwise)
		{
			rotationDirection += snapToDegrees;
		} else
		{
			rotationDirection -= snapToDegrees;
		}

		var radius = GlobalPosition.DistanceTo(attackPoint.GlobalPosition);

		var duration = GetDurationFromRadius(radius,radialSpeed,rotatingNode.Rotation,Mathf.DegToRad(rotatingNode.RotationDegrees + rotationDirection),delta);

		rotationTween = CreateTween();
		rotationTween.TweenProperty(rotatingNode,"rotation", Mathf.DegToRad(rotatingNode.RotationDegrees + rotationDirection), duration);

		RotateTimer.Start(duration + rotateCooldown);
	}

	public float GetDurationFromRadius(float radius, float radialSpeed, float currentRotation, float nextRotation, double delta)
	{
		// t = d / v
		// ArcLength = 2piR * (theta / 360)

		var radAngle = Mathf.DegToRad(Math.Abs(currentRotation - nextRotation));
		var arcLength = radAngle * radius;
		var actualRadialSpeed = radialSpeed - (radius/radiusSpeedFactor);
		var shipSpeed = actualRadialSpeed / delta; // Velocity in rad/sec

		var time = arcLength / shipSpeed;

		return (float)arcLength;
	}

	private void InstantiateRotatingNode()
	{
		rotatingNode = RotateNodeScene.Instantiate<Node2D>();

		rotatingNode.GlobalPosition = attackPoint.GlobalPosition;

		GetTree().CurrentScene.AddChild(rotatingNode);

		Reparent(rotatingNode);
	}

	public void TryMoveLeftRight(double delta)
	{
		int endOfNoMove = noMoveCount + previousDirectionCount;
		int startOfClockwiseMove = endOfNoMove + 1;
		int endOfClockwiseMove = startOfClockwiseMove + 1;

		if(previousDirection == EnemyRotateDirection.CounterClockwise)
		{
			endOfClockwiseMove += previousDirectionCount;
		}

		int startOfCounterClockwiseMove = endOfClockwiseMove + 1;

		int endOfCounterClockwiseMove = startOfCounterClockwiseMove + 1;

		if(previousDirection == EnemyRotateDirection.Clockwise)
		{
			endOfCounterClockwiseMove += previousDirectionCount;
		}

		int randomDirection = randomNumberGen.Next(0,endOfCounterClockwiseMove);

		GD.Print("Random: " + randomDirection.ToString());

		if(randomDirection >= 0 && randomDirection <= endOfNoMove)
		{
			noMoveCount = 0;
			RotateTimer.Start(rotateCooldown);
		} else if (randomDirection >= startOfClockwiseMove && randomDirection <= endOfClockwiseMove)
		{
			noMoveCount += 1;
			if(previousDirection == EnemyRotateDirection.CounterClockwise)
			{
				previousDirectionCount = 0;
			} else
			{
				previousDirectionCount += 1;
			}
			previousDirection = EnemyRotateDirection.Clockwise;
			MoveLeftOrRight(EnemyRotateDirection.Clockwise,delta);
		} else
		{
			noMoveCount += 1;
			if(previousDirection == EnemyRotateDirection.Clockwise)
			{
				previousDirectionCount = 0;
			} else
			{
				previousDirectionCount += 1;
			}
			previousDirection = EnemyRotateDirection.CounterClockwise;
			MoveLeftOrRight(EnemyRotateDirection.CounterClockwise,delta);
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		//Always Rotate toward the target
		LookAt(attackPoint.GlobalPosition);

		switch(mode)
		{
			case EnemyMode.Move:
				if(rotationTween == null || !rotationTween.IsRunning())
				{
					Move(delta);
				}
				if(CanMoveLeftRight && RotateTimer.IsStopped())
				{
					TryMoveLeftRight(delta);
				}
				break;
			case EnemyMode.Charge:
				Charge(delta);
				break;
			case EnemyMode.Attack:
				AttackTarget(delta);
				break;
			default:
				break;
		}
	}

	public void TakeDamage(WeaponBase source, float damageValue, float remainingHealth, List<DamageType> sourceTypes)
	{
		//Play Damage Animation

		if(remainingHealth <= 0)
		{
			source.EnemyKilled(this);
			deathAction();
		}
	}

	public void deathAction()
	{
		QueueFree();
	}

	public void StartMove()
	{
		//animPlayer.Play("RESET");
		mode = EnemyMode.Move;
	}

	public virtual void StartCharge()
	{
		mode = EnemyMode.Charge;
		animPlayer.Play("Shake");
	}

	public virtual void StartAttack()
	{
		animPlayer.Play("RESET"); //Currently no attack animation
		mode = EnemyMode.Attack;
	}

	public void _on_animation_player_animation_finished(StringName anim_name)
	{
		if(anim_name == "Shake")
		{
			StartAttack();
		}
	}

	public void _on_movement_area_area_entered(Area2D area)
	{
		var groups = area.GetGroups();

        if(!groups.Contains("Enemy"))
        {
            return;
        }

		EnemiesTooClose++;

		IsEnemyTooClose = true;
	}

	public void _on_movement_area_area_exited(Area2D area)
	{
		var groups = area.GetGroups();

        if(!groups.Contains("Enemy"))
        {
            return;
        }

		EnemiesTooClose--;

		if(EnemiesTooClose == 0)
		{
			IsEnemyTooClose = false;
		}
	}

	public enum EnemyMode
	{
		Move, // Enemy slowely moves toward the target
		Charge, // Enemy has reached attack range and is charging up a dash attack
		Attack, // Enemy has finished charging up and flings itself toward the target
	}

	public enum EnemyRotateDirection
	{
		Clockwise,
		CounterClockwise
	}

}
