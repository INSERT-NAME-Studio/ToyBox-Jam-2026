using Godot;

namespace ToyBoxJam2026.Scripts.Battle;

public partial class Shield : Area2D
{
	[Signal] public delegate void StartedDefendingEventHandler();
	[Signal] public delegate void FinishedDefendingEventHandler();
	
	public bool Defending;
	
	public override void _UnhandledInput(InputEvent @event)
	{
		if (@event is not InputEventMouseButton{ButtonIndex: MouseButton.Right})
		{
			return;
		}
		
		if (!Defending)
		{
			EmitSignal(SignalName.StartedDefending);
			Defending = true;
			return;
		}

		EmitSignal(SignalName.FinishedDefending);
		Defending = false;
	}
}
