using Godot;
using System;

public partial class Palyer : CharacterBody2D
{
	public const float WalkSpeed = 100.0f;
	public const float RunSpeed = 200.0f;
	public const float JumpVelocity = -350.0f;

	// Roll settings
	public const float RollSpeed = 250.0f;
	private const float RollDuration = 0.4f;
	private bool _isRolling = false;
	private float _rollTimer = 0.0f;
	private float _rollDirection = 1.0f;

	private const double DoubleTapWindow = 0.25;
	private double _lastTapTime = 0.0;
	private string _lastTapAction = "";

	private bool _isRunning = false;

	private AnimatedSprite2D _sprite;

	public override void _Ready()
	{
		_sprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		FloorSnapLength = 8.0f;
	}

	public override void _PhysicsProcess(double delta)
	{
		float dt = (float)delta;
		Vector2 velocity = Velocity;

		// 1. Gravity
		if (!IsOnFloor())
		{
			velocity += GetGravity() * dt;
		}

		// 2. Double-tap check for running
		CheckDoubleTap("move_left");
		CheckDoubleTap("move_right");

		// 3. Movement input
		Vector2 direction = Input.GetVector("move_left", "move_right", "move_up", "move_down");

		// 4. Normal jump (not while rolling)
		if (Input.IsActionJustPressed("ui_accept") && IsOnFloor() && !_isRolling)
		{
			velocity.Y = JumpVelocity;
		}

		// Optional: release the button while rising to shorten the jump
		if (Input.IsActionJustReleased("ui_accept") && velocity.Y < 0)
		{
			velocity.Y *= 0.5f;
		}

		// 5. Start a roll with Ctrl (the "roll" action in the Input Map)
		if (Input.IsActionJustPressed("roll") && IsOnFloor() && !_isRolling)
		{
			_isRolling = true;
			_rollTimer = RollDuration;
			_rollDirection = _sprite.FlipH ? -1.0f : 1.0f;
		}

		// 6. Horizontal movement
		if (_isRolling)
		{
			velocity.X = _rollDirection * RollSpeed;
			_rollTimer -= dt;
			if (_rollTimer <= 0.0f)
			{
				_isRolling = false;
			}
		}
		else if (direction.X != 0)
		{
			float speed = _isRunning ? RunSpeed : WalkSpeed;
			velocity.X = direction.X * speed;
		}
		else
		{
			_isRunning = false;
			velocity.X = Mathf.MoveToward(Velocity.X, 0, WalkSpeed);
		}

		Velocity = velocity;
		MoveAndSlide();

		// 7. Play the exact right animation
		PlayStateAnimation(direction, velocity);
	}

	private void PlayStateAnimation(Vector2 direction, Vector2 velocity)
	{
		// Don't turn around in the middle of a roll
		if (!_isRolling && direction.X != 0)
		{
			_sprite.FlipH = direction.X < 0;
		}

		string targetAnim;

		if (_isRolling)
		{
			targetAnim = "roll";
		}
		else if (!IsOnFloor())
		{
			targetAnim = velocity.Y < 0 ? "jump_air_loop" : "fall";
		}
		else if (direction.X != 0)
		{
			targetAnim = _isRunning ? "run" : "walk";
		}
		else
		{
			targetAnim = "idle";
		}

		if (_sprite.Animation != targetAnim)
		{
			_sprite.Play(targetAnim);
		}
	}

	private void CheckDoubleTap(string actionName)
	{
		if (Input.IsActionJustPressed(actionName))
		{
			double now = Time.GetTicksMsec() / 1000.0;
			_isRunning = (_lastTapAction == actionName && (now - _lastTapTime) <= DoubleTapWindow);
			_lastTapTime = now;
			_lastTapAction = actionName;
		}
	}
}
