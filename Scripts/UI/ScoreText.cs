using Godot;
using System;

public partial class ScoreText : Label
{
    float score = 0;

    public override void _Ready()
    {
        score = 0;
    }

    public void AddScore(float addedScore)
    {
        score += addedScore;
        Text = $"Score: {score}";
    }
}
