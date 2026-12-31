using Godot;

namespace ToyBoxJam2026.Scripts.Battle;

public partial class Sword : Area2D
{
	[Export] public Sprite2D Sprite;
	[Export] public CollisionPolygon2D AttackCollision;
	[Export] public AnimationPlayer AnimationPlayer;
	
	public bool Attacking;

	public override void _Ready()
	{
		AnimationPlayer.AnimationFinished += OnAttackAnimationFinished;
	}

	private void OnAttackAnimationFinished(StringName animationName)
	{
		if (animationName != "Attack")
		{
			return;
		}
		
		AnimationPlayer.Play("RESET");
		Attacking = false;
		AttackCollision.SetVisible(false);
	}
	
	public override void _UnhandledInput(InputEvent @event)
	{
		if (@event is not InputEventMouseButton{ButtonIndex: MouseButton.Left} || Attacking)
		{
			return;
		}
		
		AnimationPlayer.Play("Attack");
		Attacking = true;
		AttackCollision.SetVisible(true);
	}
}
