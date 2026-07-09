using Godot;
using System;

public partial class FullScreenControl : CheckButton
{
    public void _on_toggled(bool toggled_on)
    {
        if(toggled_on)
        {
            DisplayServer.WindowSetMode(DisplayServer.WindowMode.Fullscreen);
        } else
        {
            DisplayServer.WindowSetMode(DisplayServer.WindowMode.Windowed);
        }
    }

}
