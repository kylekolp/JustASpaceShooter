using Godot;
using System;

public partial class SegmentedBar : Control
{
    [Export]
    HBoxContainer gdSegmentBar;

    [Export]
    AnimationPlayer animPlayer;

    public bool isReloading => animPlayer.IsPlaying();

    public override void _Ready()
    {
        base._Ready();
    }

    public void setValue(float newValue)
    {
        if(gdSegmentBar.HasMethod("set_value"))
        {
            gdSegmentBar.Call("set_value",newValue);
        }
    }

    public void StartReloadAnimation()
    {
        animPlayer.Play("Reloading");
    }

    public void ResetAnimations()
    {
        animPlayer.Play("RESET");
    }

    public void _on_animation_player_animation_finished(string anim_name)
    {
        if(anim_name == "Reloading")
        {
            ResetAnimations();
        }
    }

}
