using Godot;

namespace ToyBoxJam2026.Scripts.Battle;

public partial class PlayerMovement : CharacterBody2D
{
	public const float Speed = 300.0f;
	public const float JumpVelocity = -1000.0f;
	public const int AscendingGravityMultiplayer = 2;
	public const int DescendingGravityMultiplayer = 4;
	public const int EarlyFallVelocityDivider = 8;
	public const float StopingSpeed = Speed / 5f;
	
	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;

		velocity = HandleJumping(velocity, delta);
		velocity = HandleMovement(velocity, delta);

		Velocity = velocity;
		MoveAndSlide();
	}

	private Vector2 HandleJumping(Vector2 velocity, double delta)
	{
		if (!IsOnFloor() && velocity.Y < 0)
		{
			if (Input.IsActionJustReleased("ui_accept"))
			{
				velocity.Y = JumpVelocity / EarlyFallVelocityDivider;
			}
			
			velocity.Y += GetGravity().Y * AscendingGravityMultiplayer * (float)delta;
		}
		else if (!IsOnFloor() && velocity.Y >= 0)
		{
			velocity.Y += GetGravity().Y * DescendingGravityMultiplayer * (float)delta;
		}

		if (Input.IsActionJustPressed("ui_accept") && IsOnFloor())
		{
			velocity.Y = JumpVelocity;
		}
		
		return velocity;
	}

	private Vector2 HandleMovement(Vector2 velocity, double delta)
	{
		Vector2 direction = Input.GetVector("MoveLeft", "MoveRight", "ui_up", "ui_down");
		if (direction != Vector2.Zero)
		{
			velocity.X = direction.X * Speed;
		}
		else
		{
			velocity.X = Mathf.MoveToward(Velocity.X, 0, StopingSpeed);
		}
		
		return velocity;
	}
}
