using Godot;

namespace ToyBoxJam2026.Scripts.ResourceGathering;

public partial class FinishedLabel : Label
{
	[Export] public AnimationPlayer AnimationPlayer;
	
	public void PlayFinishedAnimation()
	{
		AnimationPlayer.Play("Finished");
	}
}