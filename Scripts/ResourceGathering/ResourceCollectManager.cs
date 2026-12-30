using Godot;
using ToyBoxJam2026.Scripts.Core;
using ToyBoxJam2026.Scripts.ResourceGathering.Resources;

namespace ToyBoxJam2026.Scripts.ResourceGathering;

public partial class ResourceCollectManager : Node2D
{
	private int _woodCollected;
	private int _foodCollected;
	private int _ironCollected;
	private bool _roundFinished;

	[Export] public Player Player;

	[Export] public Label WoodCollectedLabel;
	[Export] public Label FoodCollectedLabel;
	[Export] public Label IronCollectedLabel;

	[Export] public FinishedLabel FinishedLabel;
	[Export] public Button ContinueButton;

	public override void _Ready()
	{
		if (GameState.Instance != null)
		{
			Player.Speed *= GameState.Instance.GetBallSpeedMultiplier();
		}

		Player.CollidedWithItem += OnPlayerCollision;
		Player.ResourceGatheringFinished += OnResourceGatheringFinished;

		if (ContinueButton != null)
		{
			ContinueButton.Visible = false;
			ContinueButton.Pressed += OnContinuePressed;
			
			if (FinishedLabel.AnimationPlayer != null)
			{
				FinishedLabel.AnimationPlayer.AnimationFinished += OnFinishedAnimationEnded;
			}
		}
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
		if (_roundFinished)
		{
			return;
		}

		_roundFinished = true;
		GameState.Instance?.CompleteResourceGatheringRun(_woodCollected, _foodCollected, _ironCollected);

		FinishedLabel.SetVisible(true);
		FinishedLabel.PlayFinishedAnimation();

		if (ContinueButton != null  && FinishedLabel.AnimationPlayer == null)
		{
			ShowContinueButton();
		}
	}

	private void OnContinuePressed()
	{
		if (!ResourceLoader.Exists(GameState.UpgradeHubScenePath))
		{
			GD.Print($"[Hub] Saved to GameState (W:{GameState.Instance?.Wood} F:{GameState.Instance?.Food} I:{GameState.Instance?.Iron}). Scene not created yet: {GameState.UpgradeHubScenePath}");
			return;
		}

		ContinueButton.Disabled = true;
		GetTree().ChangeSceneToFile(GameState.UpgradeHubScenePath);
	}
	
	private void OnFinishedAnimationEnded(StringName animName)
	{
		if (animName != "Finished" || ContinueButton == null)
		{
			return;
		}

		ShowContinueButton();
	}

	private void ShowContinueButton()
	{
		ContinueButton.Modulate = new Color(1f, 1f, 1f, 0f);
		ContinueButton.Visible = true;
		CreateTween().TweenProperty(ContinueButton, "modulate:a", 1f, 0.25);
	}
}
