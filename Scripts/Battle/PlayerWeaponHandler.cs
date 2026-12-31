using Godot;

namespace ToyBoxJam2026.Scripts.Battle;

public partial class PlayerWeaponHandler : Marker2D
{
	[Export] public Sword Sword;
	[Export] public Shield Shield;
	
	public override void _Ready()
	{
		Shield.StartedDefending += StartedDefending;
		Shield.FinishedDefending += FinishedDefending;
	}
	
	public const float WeaponCenterOffset = 75f;

	public override void _Process(double delta)
	{
		if (Sword.Attacking)
		{
			return;
		}
		
		UpdateWeaponsPositionAndAngle();
	}

	public void StartedDefending()
	{
		Sword.SetVisible(false);
		Shield.SetVisible(true);
	}

	public void FinishedDefending()
	{
		Sword.SetVisible(true);
		Shield.SetVisible(false);
	}

	public void UpdateWeaponsPositionAndAngle()
	{
		Vector2 mousePosition = GetGlobalMousePosition();
		Vector2 localMouseNormal = ToLocal(mousePosition).Normalized();
		
		Sword.Position = localMouseNormal * WeaponCenterOffset;
		Sword.LookAt(mousePosition);
		
		Shield.Position = localMouseNormal * WeaponCenterOffset;
		Shield.LookAt(mousePosition);
		
		if (ToLocal(mousePosition).Length() < WeaponCenterOffset)
		{
			Sword.RotationDegrees += 180;
			Shield.RotationDegrees += 180;
		}
	}
}
