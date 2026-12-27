using Godot;

namespace ToyBoxJam2026.Scripts.ResourceGatheringMinigame;

public partial class ResourceCollectManager : Node2D
{
	private int _collectedItems;

	[Export] public ResourceGatheringMinigame.Ball PlayersBall;
	[Export] public Label ScoreLabel;
	
	public override void _Ready()
	{
		PlayersBall.BallCollidedWithItem += OnBallCollision;
	}

	private void OnBallCollision()
	{
		_collectedItems++;
		ScoreLabel.Text = $"Collected: {_collectedItems}";
	}
}
