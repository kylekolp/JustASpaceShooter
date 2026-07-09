using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class BulletBase : Area2D
{
    public WeaponBase weaponSource {get; set;}

    public override void _Ready()
    {
        base._Ready();
    }

    public override void _PhysicsProcess(double delta)
    {
        SetMovement(delta);
    }

    // Sets the movement speed of the object after rotating
    public virtual void SetMovement(double delta)
    {
        GlobalPosition += Vector2.Up.Rotated(GlobalRotation) * weaponSource.bulletTravelSpeed * (float)delta;
    }

    //What happens when the bullet leaves the screen space
    public void _on_visible_on_screen_notifier_2d_screen_exited()
    {
        QueueFree();
    }

    //What happens when the bullet collides with something
    public virtual void _on_body_entered(Node2D body)
    {
        var groups = body.GetGroups();

        //If the body does not contain a group this weapon interacts with ignore it
        if(weaponSource.targetTypes.Intersect(groups).Count() <= 0)
        {
            return;
        }

        QueueFree();

        if(body.HasChildComponentofType<DamagableComponent>())
        {
            body.GetChildComponentFirst<DamagableComponent>().TakeDamage(weaponSource, weaponSource.bulletDamage, weaponSource.damageTypeList);
        }

    }

    public virtual void _on_area_entered(Area2D area)
    {
        var groups = area.GetGroups();

        if(weaponSource.targetTypes.Intersect(groups).Count() <= 0)
        {
            return;
        }

        QueueFree();

        Node2D parent = (Node2D)area.GetParent();

        if(area.HasChildComponentofType<DamagableComponent>())
        {
            area.GetChildComponentFirst<DamagableComponent>().TakeDamage(weaponSource, weaponSource.bulletDamage, weaponSource.damageTypeList);
        } else if (parent.HasChildComponentofType<DamagableComponent>())
        {
            parent.GetChildComponentFirst<DamagableComponent>().TakeDamage(weaponSource, weaponSource.bulletDamage, weaponSource.damageTypeList);
        }
    }

}