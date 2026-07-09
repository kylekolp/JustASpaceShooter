using Godot;
using System;

public partial class MusicAudioControl : AudioStreamPlayer
{
    
    [Export]
    String audioBusName;

    private int AudioBusId;

    public override void _Ready()
    {
        base._Ready();

        AudioBusId = AudioServer.GetBusIndex(audioBusName);
    }


    public void ChangeMusicValue (float value)
    {
        var db = Mathf.LinearToDb(value);

        AudioServer.SetBusVolumeDb(AudioBusId,db);
    }

}
