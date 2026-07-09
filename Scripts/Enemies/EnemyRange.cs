using Godot;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using static BulletBase;

//Enemy fires bullets slowely toward the shield. Does not charge upon getting close. Maybe instead it charges up and fires a giant bullet?
public partial class EnemyRange : EnemyBase
{
    [Export]
    WeaponBase weapon_1;

    private bool isFirstRotate = true;

    public override void StartCharge()
    {
        mode = EnemyMode.Attack;
    }

    public override void StartAttack()
    {
        
    }

    public override void _PhysicsProcess(double delta)
    {
        //Always Rotate toward the target
        LookAt(attackPoint.GlobalPosition);
        
        if(isFirstRotate)
        {
            RotateTimer.Start(4);
            isFirstRotate = false;
            weapon_1.reloadTimer.Start(2);
        }

        switch(mode)
        {
            case EnemyMode.Move:
                Move(delta);
                if(CanMoveLeftRight && RotateTimer.IsStopped())
                {
                    TryMoveLeftRight(delta);
                }
                break;
            case EnemyMode.Charge:
                //Charge(delta);
                break;
            case EnemyMode.Attack:
                //AttackTarget(delta);
                break;
            default:
                break;
        }

        if(weapon_1.isReloading)
        {
            return;
        }

        if(weapon_1.ammoCount == 0)
        {
            weapon_1.StartReload();
        } else if (canShoot && weapon_1.ammoCount > 0)
        {
            weapon_1.shoot(); //Weird Error: Ammo Count is 6 but the enemy is shooting 7 before it reloads
        }
    }


}
