using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

public partial class WeaponBase : Node2D
{
    [Export(PropertyHint.Enum,"RangeBase,Melee,Laser")]
    public string[] damageTypes;

    [Export]
    public Node2D SourceUser;

    public List<DamageType> damageTypeList;

    [Export]
    public float bulletDamage { get; set;}

    [Export]
    public float fireRate { get; set;}

    [Export]
    public float bulletTravelSpeed { get; set;}

    [Export]
    public int maxAmmoCount { get; set; }

    [Export]
    public int ammoCount { get; set; }

    [Export]
    public int ammoUsage { get; set;} //How much ammo each bullet uses

    [Export]
    public Timer fireDelayTimer { get; set;}

    [Export]
    public Timer reloadTimer;

    [Export]
    public Node2D centerOfRotation { get; set;}

    [Export]
    public PackedScene bulletPacked_1 { get; set;} //What object should be fired/created by the weapoin trigger.

    public bool isOnCooldown => (!fireDelayTimer.IsStopped());

    private bool reloadStarted = false;
    public bool isReloading => ((ammoBar is null && !reloadTimer.IsStopped()) || (ammoBar is not null && ammoBar.isReloading));

    [Export]
    bool hasUIBar = true;

    [Export]
    public AmmoBars ammoBarList;

    [Export]
    public int ammoBarIndex;

    //UI Component
    private SegmentedBar ammoBar;

    [Export(PropertyHint.Enum,"Planet,Player,Enemy,Bullet,BulletMelee")]
    public StringName[] targetTypes;

    public override void _Ready()
    {
        base._Ready();

        //ammoCount = maxAmmoCount;

        damageTypeList = new List<DamageType>();
        foreach (string type in damageTypes) {
            DamageType parsedType = (DamageType)Enum.Parse(typeof(DamageType),type);
            if(!damageTypeList.Contains(parsedType))
            {
                damageTypeList.Add(parsedType);
            }
        }

        if(hasUIBar)
        {
            ammoBar = ammoBarList.UIBars[ammoBarIndex];

            ammoBar.setValue(ammoCount);   
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);

        if(reloadStarted && !isReloading)
        {
            SetAmmo(maxAmmoCount);
            reloadStarted = false;
        }
    }

    //What happens when the weapon is fired
    public virtual void shoot()
    {
        if(isOnCooldown)
        {
            return; //Display out of ammo
        }
        
        if(ammoCount < ammoUsage)
        {
            return;
        }

        fireDelayTimer.Start(fireRate);
        
        var newBullet = SpawnBullet();

        ammoCount -= ammoUsage;

        if(hasUIBar)
        {
            ammoBar.setValue(ammoCount);
        }
    }

     //Spawns a bullet at the provided spawn point
    public virtual BulletBase SpawnBullet()
    {
        BulletBase newBullet = bulletPacked_1.Instantiate<BulletBase>();
        
        newBullet.weaponSource = this;

        GetTree().CurrentScene.AddChild(newBullet);

        newBullet.GlobalPosition = GlobalPosition;

        newBullet.GlobalRotationDegrees = centerOfRotation.GlobalRotationDegrees;

        return newBullet;
    }

    public void _on_reload_timer_timeout()
    {
        SetAmmo(maxAmmoCount);
        reloadStarted = false;
        reloadTimer.Stop();
    }

    public void GainAmmo(int ammount)
    {
        ammoCount += ammount;

        //Play gain ammo animation
        if(ammoCount > maxAmmoCount)
        {
            ammoCount = maxAmmoCount;
        }

        if(hasUIBar)
        {
            ammoBar.setValue(ammoCount);   
        }
    }

    public void SetAmmo(int ammount)
    {
        //Play gain ammo animation
        ammoCount = ammount;

        if(hasUIBar)
        {
        ammoBar.setValue(ammoCount);   
        }
    }

    public void StartReload()
    {
        //Begin Reload Animation
        if(hasUIBar)
        {
            ammoBar.StartReloadAnimation();
        } else
        {
            reloadTimer.Start();
        }
        reloadStarted = true;
    }

    public void SwapWeapon()
    {
        if(hasUIBar)
        {
            ammoBarList.PlaySwitchWeaponAnimation();
        }
    }

    //Upon killing an enemy reload ammo in the opposite gun
    public void EnemyKilled(EnemyBase enemy)
    {
        if(SourceUser is Player)
        {
            Player playerClass = (Player)SourceUser;
            playerClass.EnemyKilled(this, enemy);
        }
    }

}