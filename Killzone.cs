using Godot;

public partial class Killzone : Area2D
{
	private bool _triggered = false;

	// Connected to the Area2D's "body_entered" signal in the editor.
	private void OnBodyEntered(Node2D body)
	{
		// Only the player counts, and only once per touch
		if (body is not Palyer || _triggered)
		{
			return;
		}
		_triggered = true;

		GameState.Lives--;
		GD.Print("Lives left: " + GameState.Lives);

		if (GameState.Lives > 0)
		{
			// Still alive: restart the level
			GetTree().CallDeferred(SceneTree.MethodName.ReloadCurrentScene);
		}
		else
		{
			// No lives left: freeze the game and show GAME OVER
			GetTree().Paused = true;
			GetTree().CurrentScene.CallDeferred(Node.MethodName.AddChild, new GameOver());
		}
	}
}
