using Godot;

namespace ToyBoxJam2026.Scripts.Battle;

public partial class PlayerWeaponHandler : Marker2D
{
	[Export] public Weapon Weapon;
	public const float WeaponCenterOffset = 75f;

	public override void _Process(double delta)
	{
		if (Weapon.Attacking)
		{
			return;
		}
		
		Vector2 mousePosition = GetGlobalMousePosition();
		Vector2 localMouseNormal = ToLocal(mousePosition).Normalized();
		
		Weapon.Position = localMouseNormal * WeaponCenterOffset;
		Weapon.LookAt(mousePosition);

		if (ToLocal(mousePosition).Length() < WeaponCenterOffset)
		{
			Weapon.RotationDegrees += 180;
		}
	}
}
