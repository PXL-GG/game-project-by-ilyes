using Godot;
using System;

public partial class Coin : Area2D
{
	private static int coinCount = 0;

	public override void _Ready()
	{
		coinCount = 0;
	}

	private void _on_body_entered(Node2D body)
	{
		if (body.Name == "palyer")
		{
			coinCount++;

			Label coinLabel = GetTree().Root.GetNodeOrNull<Label>("game/CanvasLayer/CoinLabel");
			if (coinLabel != null)
			{
				coinLabel.Text = "Coins: " + coinCount;
			}

			QueueFree();
		}
	}
}
