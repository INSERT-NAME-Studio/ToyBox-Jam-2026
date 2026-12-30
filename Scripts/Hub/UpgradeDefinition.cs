using Godot;
using System.Globalization;
using ToyBoxJam2026.Scripts.Core;

namespace ToyBoxJam2026.Scripts.Hub;

[GlobalClass]
public partial class UpgradeDefinition : Resource
{
	[Export] public BuildingKind BuildingKind { get; set; }
	[Export] public string DisplayName { get; set; } = "";
	[Export(PropertyHint.MultilineText)] public string Description { get; set; } = "";

	[Export] public ResourceKind CostResource { get; set; }
	[Export(PropertyHint.Range, "1,999,1")] public int BaseCost { get; set; } = 3;
	[Export(PropertyHint.Range, "0,999,1")] public int CostStep { get; set; } = 2;
	[Export(PropertyHint.Range, "0,99,1")] public int MaxLevel { get; set; } = 5;

	[Export] public Texture2D Icon { get; set; }
	[Export] public Texture2D CostIcon { get; set; }

	[Export] public Texture2D Icon { get; set; }
	[Export] public Texture2D OverlayIcon { get; set; }
	[Export] public bool SpinOverlay { get; set; }
	[Export] public Texture2D CostIcon { get; set; }

	public int GetCostForLevel(int currentLevel) => BaseCost + CostStep * currentLevel;

	public bool IsMaxLevel(int currentLevel) => MaxLevel > 0 && currentLevel >= MaxLevel;

	public string GetEffectValueText(int level) => BuildingKind switch
	{
		BuildingKind.Windmill => $"Speed x{GameState.GetBallSpeedMultiplier(level).ToString("0.0", CultureInfo.InvariantCulture)}",
		BuildingKind.Mine => $"+{GameState.GetMineBonusPerCircle(level)} all / run",
		BuildingKind.Castle => $"ATK {GameState.GetPlayerAttack(level)}",
		_ => ""
	};
}
