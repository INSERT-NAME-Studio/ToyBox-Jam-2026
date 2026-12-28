using Godot;

namespace ToyBoxJam2026.Scripts.ResourceGathering.Resources;

public partial class BaseResource : Area2D
{
	[Export] public AnimationPlayer AnimationPlayer;
	
	public override void _Ready()
	{
		AnimationPlayer.Play("Idle");
	}

	public void OnBodyEntered(Node body)
	{
		if (body is not Player player)
		{
			return;
		}
		
		player.OnCollisionWithItem(this);
		QueueFree();
	}
}
