using Godot;

namespace ToyBoxJam2026.Scripts.Battle;

public partial class BattlePlayer : CharacterBody2D
{
	//Movement constants
	public const float Speed = 300.0f;
	public const float JumpVelocity = -1000.0f;
	public const int AscendingGravityMultiplayer = 2;
	public const int DescendingGravityMultiplayer = 4;
	public const int EarlyFallVelocityDivider = 8;
	public const float StopingSpeed = Speed / 5f;
	
	//Weapon stuff
	[Export] public Weapon Weapon;
	public const float WeaponCenterOffset = 75f;
	
	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;

		// Add the gravity.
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

		// Handle Jump.
		if (Input.IsActionJustPressed("ui_accept") && IsOnFloor())
		{
			velocity.Y = JumpVelocity;
		}

		// Get the input direction and handle the movement/deceleration.
		// As good practice, you should replace UI actions with custom gameplay actions.
		Vector2 direction = Input.GetVector("MoveLeft", "MoveRight", "ui_up", "ui_down");
		if (direction != Vector2.Zero)
		{
			velocity.X = direction.X * Speed;
		}
		else
		{
			velocity.X = Mathf.MoveToward(Velocity.X, 0, StopingSpeed);
		}

		Velocity = velocity;
		MoveAndSlide();
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (@event is not InputEventMouseMotion mouseMotionEvent || Weapon.Attacking)
		{
			return;
		}

		Vector2 mousePosition = mouseMotionEvent.Position;
		Vector2 localMousePosition = ToLocal(mousePosition);
		Vector2 localMouseNormal = localMousePosition.Normalized();
		
		Weapon.Position = localMouseNormal * WeaponCenterOffset;
		Weapon.LookAt(mousePosition);

		if (localMousePosition.Length() < WeaponCenterOffset)
		{
			Weapon.RotationDegrees += 180;
		}
	}
}
