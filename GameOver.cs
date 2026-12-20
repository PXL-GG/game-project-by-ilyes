using Godot;

public partial class GameOver : CanvasLayer
{
	public override void _Ready()
	{
		// Keep working even though the game is paused
		ProcessMode = ProcessModeEnum.Always;
		Layer = 100;

		// Dark background over the whole screen
		var dim = new ColorRect();
		dim.Color = new Color(0, 0, 0, 0.75f);
		dim.SetAnchorsPreset(Control.LayoutPreset.FullRect);
		AddChild(dim);

		// Centers everything
		var center = new CenterContainer();
		center.SetAnchorsPreset(Control.LayoutPreset.FullRect);
		AddChild(center);

		var box = new VBoxContainer();
		box.AddThemeConstantOverride("separation", 30);
		center.AddChild(box);

		// Big title
		var title = new Label();
		title.Text = "GAME OVER";
		title.HorizontalAlignment = HorizontalAlignment.Center;
		title.AddThemeFontSizeOverride("font_size", 96);
		title.AddThemeColorOverride("font_color", Colors.Red);
		box.AddChild(title);

		// Retry button
		var retry = new Button();
		retry.Text = "Retry";
		retry.CustomMinimumSize = new Vector2(220, 50);
		retry.Pressed += OnRetry;
		box.AddChild(retry);

		// Quit button
		var quit = new Button();
		quit.Text = "Quit";
		quit.CustomMinimumSize = new Vector2(220, 50);
		quit.Pressed += OnQuit;
		box.AddChild(quit);

		retry.GrabFocus();
	}

	private void OnRetry()
	{
		GameState.Reset();
		GetTree().Paused = false;
		GetTree().ReloadCurrentScene();
	}

	private void OnQuit()
	{
		GetTree().Quit();
	}
}
