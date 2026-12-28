using Godot;

namespace ToyBoxJam2026.Scripts.ResourceGathering.Resources;

public partial class BaseResource : Area2D
{
	[Export] public AnimationPlayer AnimationPlayer;
	[Export] public AudioStream CollisionSound;
	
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
		
		PlayOneShotSound();
		player.OnCollisionWithItem(this);
		QueueFree();
	}

	public void PlayOneShotSound()
	{
		AudioStreamPlayer sfx = new AudioStreamPlayer
		{
			Stream = CollisionSound,
			VolumeDb = -5,
			PitchScale = (float)GD.RandRange(0.9, 1.1)
		};

		GetTree().CurrentScene.AddChild(sfx);
		sfx.Finished += sfx.QueueFree;
		sfx.Play();
	}
}
