
using Godot;
using System;

public partial class Palyer : CharacterBody2D
{
	public const float WalkSpeed = 100.0f;
	public const float RunSpeed = 200.0f;
	public const float AutoRollSpeed = 240.0f;
	public const float JumpVelocity = -350.0f;

	private const double DoubleTapWindow = 0.25;
	private double _lastTapTime = 0.0;
	private string _lastTapAction = "";

	private bool _isCharging = false;
	private float _chargeTime = 0.0f;
	private bool _isRunning = false;
	private bool _isSliding = false;
	private float _slopeCoyoteTimer = 0.0f;
	private float _autoRollDirection = 0.0f;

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

		// 4. Jump charging & release
		if (Input.IsActionJustPressed("jump") && velocity.Y < 0)
		{
velocity.Y * = 0.5f;
		if (_isCharging)
		{
			if (Input.IsActionPressed("ui_accept") && IsOnFloor())
			{
				_chargeTime += dt;
			}
			else
			{
				if (_chargeTime >= 1.5f) velocity.Y = -500.0f;
				else if (_chargeTime >= 1.0f) velocity.Y = -430.0f;
				else if (_chargeTime >= 0.5f) velocity.Y = -360.0f;
				else velocity.Y = JumpVelocity;

				_isCharging = false;
				_slopeCoyoteTimer = 0.0f;
			}
		}

		// 5. Slope detection: ONLY start sliding when actively walking down the slope
		if (IsOnFloor() && GetFloorAngle() > 0.15f)
		{
			Vector2 normal = GetFloorNormal();
			if (Mathf.Abs(normal.X) > 0.05f)
			{
				float downhillDir = Mathf.Sign(normal.X);
				bool pressingDownhill = direction.X != 0 && Mathf.Sign(direction.X) == downhillDir;
				bool pressingUphill = direction.X != 0 && Mathf.Sign(direction.X) != downhillDir;

				if (pressingUphill)
				{
					// Walking up: never slide, cancel any active slide
					_isSliding = false;
					_slopeCoyoteTimer = 0.0f;
				}
				else if (pressingDownhill)
				{
					// Walking down: start sliding!
					_isSliding = true;
					_autoRollDirection = downhillDir;
					_slopeCoyoteTimer = 0.12f;
				}
				else if (_isSliding)
				{
					// Already sliding down and let go of keys: keep sliding to the bottom
					_slopeCoyoteTimer = 0.12f;
				}
			}
		}
		else if (IsOnFloor())
		{
			// Reached flat ground: stop sliding
			_isSliding = false;
			_slopeCoyoteTimer = 0.0f;
		}

		if (_slopeCoyoteTimer > 0.0f)
		{
			_slopeCoyoteTimer -= dt;
		}

		bool isRolling = _isSliding && _slopeCoyoteTimer > 0.0f && !_isCharging && velocity.Y >= -10.0f;

		// 6. Horizontal movement
		if (isRolling)
		{
			velocity.X = _autoRollDirection * AutoRollSpeed;
		}
		else if (direction.X != 0 && !_isCharging)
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
		PlayStateAnimation(direction, velocity, isRolling);
	}

	private void PlayStateAnimation(Vector2 direction, Vector2 velocity, bool isRolling)
	{
		if (isRolling && _autoRollDirection != 0)
		{
			_sprite.FlipH = _autoRollDirection < 0;
		}
		else if (direction.X != 0)
		{
			_sprite.FlipH = direction.X < 0;
		}

		string targetAnim;

		if (isRolling)
		{
			targetAnim = "roll";
		}
		else if (!IsOnFloor())
		{
			targetAnim = velocity.Y < 0 ? "jump_air_loop" : "fall";
		}
		else if (_isCharging)
		{
			targetAnim = "jump_start";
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
