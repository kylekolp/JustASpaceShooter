using Godot;
using System;

public partial class PlayerLives : Control
{
    [Export]
    TextureRect lifeTexture;

    private int lifeTextureLength = 60;

    [Export]
    public int lives = 3; //How many lives the player has

    public override void _Ready()
    {
        SetLives(lives);
    }

    public void SetLives(int newLives)
    {
        lives = newLives;
        lifeTexture.Size = new Vector2(lifeTextureLength * lives,lifeTexture.Size.Y);
    }
}
