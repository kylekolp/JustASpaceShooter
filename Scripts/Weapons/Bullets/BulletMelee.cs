using Godot;
using System;
using System.Linq;

public partial class BulletMelee : BulletBase
{

	[Export]
	AnimationPlayer animationPlayer;

	public override void _Ready()
	{
		base._Ready();
		animationPlayer.Play("Slash");
	}

	public override void _PhysicsProcess(double delta)
	{
		//Do Nothing. _Ready calls the animation.
	}

	public override void SetMovement(double delta)
	{
		//Doesnt move. Sticks with the player actually
	}

	public void _on_animation_player_animation_finished(string anim_name)
	{
		if(anim_name == "Slash")
		{
			QueueFree();
		}
	}

	public override void _on_body_entered(Node2D body)
	{
		var groups = body.GetGroups();

		//If the body does not contain a group this weapon interacts with ignore it
		if(weaponSource.targetTypes.Intersect(groups).Count() <= 0)
		{
			return;
		}

		//Do not queue free as the bullet queue free's on its own.

		if(body.HasChildComponentofType<DamagableComponent>())
		{
			body.GetChildComponentFirst<DamagableComponent>().TakeDamage(weaponSource, weaponSource.bulletDamage, weaponSource.damageTypeList);
		}

	}

	public override void _on_area_entered(Area2D area)
	{
		var groups = area.GetGroups();

		//If the body does not contain a group this weapon interacts with ignore it
		if(weaponSource.targetTypes.Intersect(groups).Count() <= 0)
		{
			return;
		}

		//Do not queue free as the bullet queue free's on its own.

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
