using Godot;
using ToyBoxJam2026.Scripts.ResourceGathering.Resources;

namespace ToyBoxJam2026.Scripts.ResourceGathering;

public partial class ResourceCollectManager : Node2D
{
	private int _woodCollected;
	private int _foodCollected;
	private int _ironCollected;

	[Export] public Player Player;
	
	[Export] public Label WoodCollectedLabel;
	[Export] public Label FoodCollectedLabel;
	[Export] public Label IronCollectedLabel;

	[Export] public FinishedLabel FinishedLabel;
	
	public override void _Ready()
	{
		Player.CollidedWithItem += OnPlayerCollision;
		Player.ResourceGatheringFinished += OnResourceGatheringFinished;
	}

	private void OnPlayerCollision(BaseResource baseResource)
	{
		if (baseResource is WoodResource)
		{
			_woodCollected++;
			WoodCollectedLabel.Text = $"Wood Collected: {_woodCollected}";
		}
		else if (baseResource is FoodResource)
		{
			_foodCollected++;
			FoodCollectedLabel.Text = $"Food Collected: {_foodCollected}";
		}
		else if (baseResource is IronResource)
		{
			_ironCollected++;
			IronCollectedLabel.Text = $"Iron Collected: {_ironCollected}";
		}
		else
		{
			GD.PrintErr("Man, what was that thing? (Player collided with unknown resources)");
		}
	}

	private void OnResourceGatheringFinished()
	{
		FinishedLabel.SetVisible(true);
		FinishedLabel.PlayFinishedAnimation();
	}
}
