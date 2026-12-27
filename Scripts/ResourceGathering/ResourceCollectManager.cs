using Godot;

namespace ToyBoxJam2026.Scripts.ResourceGathering;

public partial class ResourceCollectManager : Node2D
{
	private int _collectedItems;

	[Export] public Player Player;
	[Export] public Label ScoreLabel;
	
	public override void _Ready()
	{
		Player.CollidedWithItem += OnBallCollision;
	}

	private void OnBallCollision()
	{
		_collectedItems++;
		ScoreLabel.Text = $"Collected: {_collectedItems}";
	}
}
