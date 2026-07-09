using Godot;
using System;

public partial class InGameOptionsPanel : Panel
{
    [Export]
    Label title;

    [Export]
    VBoxContainer buttonControls;

    [Export]
    OptionsPanel optionsPanel;

    [Export]
    public MusicAudioControl musicAudioControl;

    public override void _Ready()
    {
        base._Ready();

        title.Visible = true;
        buttonControls.Visible = true;
        optionsPanel.Visible = false;

        optionsPanel.musicAudioControl = musicAudioControl;

        Visible = false;
    }

    public void _on_resume_pressed()
    {
        Resume();
    }

    public void _on_options_button_pressed()
    {
        //Options Panel Open
        buttonControls.Visible = false;
        optionsPanel.Visible = true;
        title.Visible = false;
    }

    public void _on_main_menu_button_pressed()
    {
        GetTree().ChangeSceneToFile("res://Scripts/Menu/MainMenu.cs");
    }

    public void Resume()
    {
        Visible = false;
        GetTree().Paused = false;
    }

    public void Pause()
    {
        Visible = true;
        GetTree().Paused = true;
    }

    public void TestPauseToggle()
    {
        if(Input.IsActionJustPressed("Escape"))
        {
            if(optionsPanel.Visible)
            {
                title.Visible = true;
                buttonControls.Visible = true;
                optionsPanel.Visible = false;
                return;
            }

            if(GetTree().Paused == true)
            {
                Resume();
            } else
            {
                Pause();
            }
        }
    }

    public override void _Process(double delta)
    {
        base._Process(delta);

        TestPauseToggle();
    }


}
