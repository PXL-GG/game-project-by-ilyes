using Godot;
using System;

public partial class Killzone : Area2D
{
	private void OnBodyEntered(Node2D body)
	{
		// Checks if the object entering the killzone is your player node
		if (body.Name == "palyer")
		{
			// Reloads the current scene after the physics step finishes
			GetTree().CallDeferred("reload_current_scene");
		}
	}
}
