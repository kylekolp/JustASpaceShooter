using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using static BulletBase;

[GlobalClass]
public partial class DamagableComponent : Node2D
{

    [Export]
    Node2D Actor; //The root node of this scene/object. (The node this component is apart of)

    [Export]
    public int health;

    public int startingHealth;

    [Export(PropertyHint.Enum,"RangeBase,Melee,Laser,EnemyCollision")]
    public string[] validDamageTypes;

    private List<DamageType> _validDamageTypes;

    public override void _Ready()
    {
        startingHealth = health;

        _validDamageTypes = new List<DamageType>();

        foreach (string type in validDamageTypes) {
            DamageType parsedType = (DamageType)Enum.Parse(typeof(DamageType),type);
            if(!_validDamageTypes.Contains(parsedType))
            {
                _validDamageTypes.Add(parsedType);
            }
        }
    }

    public virtual void TakeDamage(WeaponBase source, float damageValue, List<DamageType> sourceTypes)
    {

        if(!(_validDamageTypes.Intersect(sourceTypes).Count() > 0))
        {
            return;
        }

        if(health <= 0)
        {
            return;
        }

        health -= (int)damageValue;

        //GD.Print("Took Damage");

        if(Actor is IDamageable damageItem)
        {
            damageItem.TakeDamage(source,damageValue, health, sourceTypes);

            if(health <= 0)
            {
                damageItem.deathAction();
            }
        }
    }

}

public enum DamageType
{
    RangeBase,
    Melee,
    Laser,
    EnemyCollision
}

public interface IDamageable
{
    //What happens when the actor takes damage (usually just the animation)
    public void TakeDamage(WeaponBase source, float damageValue, float remainingHealth, List<DamageType> sourceTypes);

    //What happens when the actor is out of health
    public void deathAction();
}