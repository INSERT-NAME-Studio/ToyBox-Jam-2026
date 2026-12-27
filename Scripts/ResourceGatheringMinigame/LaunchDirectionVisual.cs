using Godot;

namespace ToyBoxJam2026.Scripts.ResourceGatheringMinigame;

public partial class LaunchDirectionVisual : Line2D
{
	public void UpdateLine(RayCast2D ray)
	{
		ClearPoints();
				
		AddPoint(ToLocal(ray.ToGlobal(Vector2.Zero)));
		AddPoint(ToLocal(ray.ToGlobal(ray.TargetPosition)));
	}
}