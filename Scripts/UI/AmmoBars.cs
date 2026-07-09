using Godot;
using System;
using System.Collections.Generic;

public partial class AmmoBars : Control
{
    [Export]
    public SegmentedBar[] UIBars;

    [Export]
    public AnimationPlayer animPlayer;

    private int equippedWeapon = 1; //1 or 2

    public void PlaySwitchWeaponAnimation()
    {
        if(equippedWeapon == 2) //Range is now equipped
        {
            animPlayer.Play("SwitchWeaponToRange");
            equippedWeapon = 1;
        } else if (equippedWeapon == 1) //Melee is now equipped
        {
            animPlayer.Play("SwitchWeaponToMelee");
            equippedWeapon = 2;
        } else //Neither is equipped
        {
            ResetAnimations();
            equippedWeapon = 0;
        }
    }

    public void ResetAnimations()
    {
        animPlayer.Play("RESET");
    }
}
