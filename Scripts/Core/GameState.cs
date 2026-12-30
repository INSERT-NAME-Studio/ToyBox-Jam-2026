using Godot;
using System;
namespace ToyBoxJam2026.Scripts.Core;

public enum ResourceKind
{
	Wood,
	Food,
	Iron
}

public enum BuildingKind
{
	Windmill,
	Mine,
	Castle
}

public partial class GameState : Node
{
	public static GameState Instance { get; private set; }

	public const string ResourceGatheringScenePath = "res://Scenes/ResourceGathering/ResourceCollect.tscn";
	public const string UpgradeHubScenePath = "res://Scenes/Hub/UpgradeHub.tscn";
	public const string BossBattleScenePath = ""; 

	public const float BallSpeedBonusPerLevel = 0.2f;
	public const int MineBonusPerLevel = 1;
	public const int BasePlayerAttack = 10;
	public const int AttackBonusPerLevel = 5;

	public int Wood { get; private set; }
	public int Food { get; private set; }
	public int Iron { get; private set; }

	public int WindmillLevel { get; private set; }
	public int MineLevel { get; private set; }
	public int CastleLevel { get; private set; }

	public bool PendingNewCircle { get; private set; }

	public override void _EnterTree()
	{
		Instance = this;
	}

	public int GetResource(ResourceKind kind) => kind switch
	{
		ResourceKind.Wood => Wood,
		ResourceKind.Food => Food,
		ResourceKind.Iron => Iron,
		_ => 0
	};

	public void AddResources(int wood, int food, int iron)
	{
		Wood += wood;
		Food += food;
		Iron += iron;
	}

	public bool TrySpend(ResourceKind kind, int amount)
	{
		if (GetResource(kind) < amount)
		{
			return false;
		}

		switch (kind)
		{
			case ResourceKind.Wood: Wood -= amount; break;
			case ResourceKind.Food: Food -= amount; break;
			case ResourceKind.Iron: Iron -= amount; break;
		}

		return true;
	}

	public int GetBuildingLevel(BuildingKind kind) => kind switch
	{
		BuildingKind.Windmill => WindmillLevel,
		BuildingKind.Mine => MineLevel,
		BuildingKind.Castle => CastleLevel,
		_ => 0
	};

	public void IncrementBuildingLevel(BuildingKind kind)
	{
		switch (kind)
		{
			case BuildingKind.Windmill: WindmillLevel++; break;
			case BuildingKind.Mine: MineLevel++; break;
			case BuildingKind.Castle: CastleLevel++; break;
		}
	}

	public void CompleteResourceGatheringRun(int wood, int food, int iron)
	{
		AddResources(wood, food, iron);
		PendingNewCircle = true;
	}

	public int ConsumeNewCircleBonus()
	{
		if (!PendingNewCircle)
		{
			return 0;
		}

		PendingNewCircle = false;
		int bonus = GetMineBonusPerCircle(MineLevel);

		if (bonus > 0)
		{
			AddResources(bonus, bonus, bonus);
		}

		return bonus;
	}

	public float GetBallSpeedMultiplier() => GetBallSpeedMultiplier(WindmillLevel);
	public static float GetBallSpeedMultiplier(int level) => 1f + level * BallSpeedBonusPerLevel;

	public int GetMineBonusPerCircle() => GetMineBonusPerCircle(MineLevel);
	public static int GetMineBonusPerCircle(int level) => level * MineBonusPerLevel;

	public int GetPlayerAttack() => GetPlayerAttack(CastleLevel);
	public static int GetPlayerAttack(int level) => BasePlayerAttack + level * AttackBonusPerLevel;

	public void PlayOneShotSound(AudioStream stream, float volumeDb = -4f, float pitchSpread = 0.1f)
	{
		if (stream == null)
		{
			return;
		}

		var sfx = new AudioStreamPlayer
		{
			Stream = stream,
			VolumeDb = volumeDb,
			PitchScale = (float)GD.RandRange(1f - pitchSpread, 1f + pitchSpread)
		};

		AddChild(sfx);
		sfx.Finished += sfx.QueueFree;
		sfx.Play();
	}
}
