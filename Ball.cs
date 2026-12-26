using Godot;
using Vector2 = Godot.Vector2;

namespace ToyBoxJam2026;

public partial class Ball : RigidBody2D
{
	private const float SPEED = 1000;
	private Vector2 _lastPosition;
	
	private const int CancelRadius = 30;
	private const float MaxRayLength = 100f;
	private bool _dragging;
	private bool _alreadyLaunched;
	
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (_alreadyLaunched)
		{
			return;
		}
		
		MeshInstance2D mesh = GetNode<MeshInstance2D>("MeshInstance2D");
		RayCast2D ray = GetNode<RayCast2D>("RayCast2D");
		
		if (@event is InputEventMouseButton mouseEvent && mouseEvent.ButtonIndex == MouseButton.Left)
		{
			if (!_dragging && mouseEvent.Pressed)
			{
				_dragging = true;
				GD.Print("Dragging: " + _dragging);
			}
			if (_dragging && !mouseEvent.Pressed)
			{
				_dragging = false;

				if ((ray.TargetPosition - ray.ToLocal(GetGlobalMousePosition())).Length() >= CancelRadius)
				{
					LaunchBall(ray);
				}
				
				GD.Print("Dragging: " + _dragging);
			}
		}
		else
		{
			if (@event is InputEventMouseMotion && _dragging)
			{
				ray.Position = mesh.Position;
				
				Vector2 normalizedLocalMousePosition = ray.ToLocal(GetGlobalMousePosition()).Normalized();
				float localMousePositionLength = ray.ToLocal(GetGlobalMousePosition()).Length() >= MaxRayLength ? 
					MaxRayLength : ray.ToLocal(GetGlobalMousePosition()).Length();
				
				ray.TargetPosition = localMousePositionLength * normalizedLocalMousePosition * -1;
			}
		}
	}

	private void LaunchBall(RayCast2D ray)
	{
		LinearVelocity = ray.TargetPosition / MaxRayLength * SPEED;
		_alreadyLaunched = true;
	}
}
