using Godot;

namespace ToyBoxJam2026.Scripts.ResourceGatheringMinigame;

public partial class LaunchDirection : RayCast2D
{
	public void UpdateRay(int maxRayLength, int rayOffsetFromMeshCenter)
	{
		Vector2 normalizedLocalMousePosition = ToLocal(GetGlobalMousePosition()).Normalized();
		float localMousePositionLength = ToLocal(GetGlobalMousePosition()).Length() >= maxRayLength 
			? maxRayLength 
			: ToLocal(GetGlobalMousePosition()).Length();
				
		Position = normalizedLocalMousePosition * rayOffsetFromMeshCenter * -1;
		TargetPosition = localMousePositionLength * normalizedLocalMousePosition * -1;
	}
}