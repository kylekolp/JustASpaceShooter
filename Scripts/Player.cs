using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class Player : CharacterBody2D, IDamageable
{
    public float health => (healthComponent.health);

    [Export]
    Node2D centerOfRotation;
    public Vector2 rotationPoint;

    [Export]
    float radialSpeed = 3.5f;
    
    [Export]
    float radiusSpeedFactor = 50;

    [Export]
    float verticalSpeed = 100f;

    [Export]
    public float radius = 1f;

    [Export]
    public float maxRadius = 80;

    [Export]
    public float minRadius = 9;

    [Export]
    public double angle = 0f;

    [Export]
    WeaponBase weapon_1;

    [Export]
    WeaponBase weapon_2;

    [Export]
    Timer weaponSwapTimer;

    private float weapon1_reloadIncrementOG;
    private float weapon2_reloadIncrementOG;

    private float weapon1_reloadIncrement;
    private float weapon2_reloadIncrement;

    float snapToDegrees = 15;

    private Tween rotationTween;

    private List<int> radialIncrementList;

    private bool isReloading => (weapon_1.isReloading || weapon_2.isReloading);

    [Export]
    int ammoRegenMult = 3;
    
    [Export]
    private SegmentedBar healthBar;

    [Export]
    public DamagableComponent healthComponent;

    [Export]
    PlayerLives lifeBar;

    [Export]
    ScoreText score;

    private float init_rotation;

    public bool IsInRegenArea = false;

    [Export]
    InGameOptionsPanel optionsPanel;

    public override void _Ready()
    {
        base._Ready();

        rotationPoint = centerOfRotation.GlobalPosition;
        MotionMode = MotionModeEnum.Floating;

        Reparent(centerOfRotation);

        radialIncrementList = new List<int>();

        init_rotation = Rotation; 

        for(int i = 0; i <= 360; i = i + (int)snapToDegrees)
        {
            radialIncrementList.Add(i);
        }
    }

    public void CalculateMovement(double delta)
    {
        var playerInput = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");

        radius = rotationPoint.DistanceTo(GlobalPosition);

        Rotation = init_rotation;

        //Rotate Player around planet
        if(playerInput.X != 0)
        {
            if(rotationTween != null && rotationTween.IsRunning())
            {
                rotationTween.Stop();
            }

            int rotationDirection = 1;

            if(playerInput.X > 0 )
            {
                rotationDirection = 1;
            } else
            {
                rotationDirection = -1;
            }

            var actualRadialSpeed = radialSpeed - (radius/radiusSpeedFactor);

            centerOfRotation.Rotate((float)(rotationDirection * actualRadialSpeed * delta));

        }

        Vector2 verticalVelocity = Vector2.Zero;

        //Increase Player Radius from Planet
        if(playerInput.Y != 0)
        {
            if(radius >= maxRadius && playerInput.Y < 0)
            {
                verticalVelocity = Vector2.Zero;
            } else if (radius <= minRadius && playerInput.Y > 0)
            {
                verticalVelocity = Vector2.Zero;
            } else
            {
                Vector2 directionFromCenter = rotationPoint.DirectionTo(GlobalPosition).Normalized();

                if(playerInput.Y > 0)
                {
                    directionFromCenter = directionFromCenter * -1;
                }

                verticalVelocity = directionFromCenter * verticalSpeed;
            }
        }

        Velocity = verticalVelocity;
    }
    
    public void ReleaseMovement(double delta)
    {
        var direction = 0;

        //If we release the arrow key the ship should tween toward the closest snap segment if its in the direction
        if(Input.IsActionJustReleased("ui_left"))
        {
            direction = -1;
        } else if (Input.IsActionJustReleased("ui_right"))
        {
            direction = 1;
        }

        if(direction == 0) return;

        var currentRotation = centerOfRotation.RotationDegrees;

        var closestSnap = radialIncrementList.Min(i => (Math.Abs(currentRotation - i), i)).i;

        int currentIndex = radialIncrementList.IndexOf(closestSnap);

        int nextSnap = 0;

        if(direction == 1)
        {
            if(closestSnap > currentRotation)
            {
            nextSnap = closestSnap;
            } else
            {
              nextSnap = radialIncrementList[currentIndex + direction];
            }
        } else
        {
            if(closestSnap < currentRotation)
            {
            nextSnap = closestSnap;
            } else
            {
              nextSnap = radialIncrementList[currentIndex + direction];
            }
        }

        var duration = GetDurationFromRadius(radius,radialSpeed,Mathf.DegToRad(currentRotation),Mathf.DegToRad(nextSnap),delta);

        //GD.Print($"Next Snap: {nextSnap} : Duration {duration}");

        rotationTween = CreateTween();
        rotationTween.TweenProperty(centerOfRotation,"rotation", Mathf.DegToRad(nextSnap), duration);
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

    public void Reload()
    {
        //GD.Print("Reloading...");
        // weapon1_reloadIncrement = (float)(reloadTimer.WaitTime / (weapon_1.maxAmmoCount - weapon_1.ammoCount));
        // weapon2_reloadIncrement = (float)(reloadTimer.WaitTime / (weapon_2.maxAmmoCount - weapon_2.ammoCount));
        
        // weapon1_reloadIncrementOG = weapon1_reloadIncrement;
        // weapon2_reloadIncrementOG = weapon2_reloadIncrement;
        
        //reloadTimer.Start(weaponReloadTime);

        weapon_1.StartReload();
        weapon_2.StartReload();
        //Play reload animation
    }
    public override void _PhysicsProcess(double delta)
    {
        //Fix angle if needed
        if(centerOfRotation.Rotation > 2 * Math.PI)
        {
            centerOfRotation.Rotation = (float)(centerOfRotation.Rotation - (2 * Math.PI));
        } else if(centerOfRotation.Rotation < 0)
        {
            centerOfRotation.Rotation = (float)(centerOfRotation.Rotation + (2 * Math.PI));
        }

        if(!isReloading && !IsInRegenArea)
        {

            //Swap Weapon
            if(Input.IsActionPressed("switch_weapon") && weaponSwapTimer.IsStopped())
            {
                SwapWeapons();
            }

            //Shoot
            if (Input.IsActionPressed("shoot")) {
                weapon_1.shoot();
            }

            //Reload
            if(Input.IsActionPressed("reload"))
            {
                Reload();
            }
        }

        CalculateMovement(delta);

        if (rotationTween == null || !rotationTween.IsRunning())
        {
            ReleaseMovement(delta);
        }

        MoveAndSlide();
    }

    public void SwapWeapons()
    {
        //GD.Print("Weapon Switched!");
        weapon_1.SwapWeapon();
        weaponSwapTimer.Start();
        WeaponBase tempWeapon = weapon_1;
        weapon_1 = weapon_2;
        weapon_2 = tempWeapon;
    }

    public void EnemyKilled(WeaponBase weaponUsed, EnemyBase enemy)
    {
        WeaponBase weaponGainingAmmo;
        int ammoGained = 0;

        if(weaponUsed == weapon_1)
        {
            weaponGainingAmmo = weapon_2;
        } else
        {
            weaponGainingAmmo = weapon_1;
        }

        ammoGained = (int)Math.Round(((double)weaponGainingAmmo.maxAmmoCount) / ammoRegenMult);

        weaponGainingAmmo.GainAmmo(ammoGained);

        score.AddScore(enemy.Score);
    }

    public void TakeDamage(WeaponBase source, float damageValue, float remainingHealth, List<DamageType> sourceTypes)
    {
        healthBar.setValue(remainingHealth);

        //GD.Print($"Player Remaining Health = {health}");

        //Play Damage Animation

    }

    public void deathAction()
    {
        GD.Print("Player Died!");

        GD.Print("Remaining Lives!");
        lifeBar.SetLives(lifeBar.lives-1);
        healthBar.setValue(healthComponent.startingHealth);
        healthComponent.health = healthComponent.startingHealth;
        
        if(lifeBar.lives == 0)
        {
            GD.Print("Game Over!");
            QueueFree();
        }
        //throw new NotImplementedException();
    }

    public void _on_collision_area_2d_body_entered(Node2D body)
    {
        var groups = body.GetGroups();

        if(!groups.Contains("Enemy"))
        {
            return;
        }

        EnemyBase enemy = (EnemyBase)body;
        List<DamageType> damageTypes = new List<DamageType>() { DamageType.EnemyCollision};

        healthComponent.TakeDamage(null,enemy.collisionDamage,damageTypes);

        enemy.deathAction();

        // if(weaponSource.targetTypes.Intersect(groups).Count() <= 0)
        // {
        //     return;
        // }

        // QueueFree();

        // Node2D parent = (Node2D)area.GetParent();

        // if(area.HasChildComponentofType<DamagableComponent>())
        // {
        //     area.GetChildComponentFirst<DamagableComponent>().TakeDamage(weaponSource, weaponSource.bulletDamage, weaponSource.damageTypeList);
        // } else if (parent.HasChildComponentofType<DamagableComponent>())
        // {
        //     parent.GetChildComponentFirst<DamagableComponent>().TakeDamage(weaponSource, weaponSource.bulletDamage, weaponSource.damageTypeList);
        // }
    }

}