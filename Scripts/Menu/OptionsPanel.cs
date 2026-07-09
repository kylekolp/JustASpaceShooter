using Godot;
using System;

public partial class OptionsPanel : Panel
{
    [Export]
    public MusicAudioControl musicAudioControl;

    [Export]
    VBoxContainer parentMenuButtons;
    
    [Export]
    Label parentMenuTitle;

    public void _on_music_slider_value_changed(float value)
    {
        musicAudioControl.ChangeMusicValue(value);
    }

    public void _on_close_options_button_pressed()
    {
        if(parentMenuTitle != null)
        {
            parentMenuTitle.Visible = true;
        }

        parentMenuButtons.Visible = true;
        Visible = false;
    }
}
