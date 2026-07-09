using Godot;
using System;

public partial class MainMenu : Control
{

    [Export]
    VBoxContainer mainButtons;

    [Export]
    OptionsPanel optionsPanel;

    public override void _Ready()
    {
        base._Ready();

        mainButtons.Visible = true;
        optionsPanel.Visible = false;
    }

    public void _on_start_game_button_pressed()
    {
        GetTree().ChangeSceneToFile("res://Scenes/GameManagement/MainScene.tscn");
    }

    public void _on_options_button_pressed()
    {
        GD.Print("Options Pressed");

        mainButtons.Visible = false;
        optionsPanel.Visible = true;
    }

    public void _on_quit_game_button_pressed()
    {
        GetTree().Quit();
    }

    public void _on_close_options_button_pressed()
    {
        mainButtons.Visible = true;
        optionsPanel.Visible = false;
    }
}
