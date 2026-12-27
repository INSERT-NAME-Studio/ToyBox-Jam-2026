using Godot;

namespace ToyBoxJam2026.Scripts.ResourceGatheringMinigame;

public partial class Ball : RigidBody2D
{
	[Signal] public delegate void BallCollidedWithItemEventHandler();
	
	[Export] public float Speed = 3500;
	[Export] public int MaxRayLength = 100;
	
	private const int CancelRadius = 30;
	private const int RayOffsetFromMeshCenter = 40;
	
	private bool _dragging;
	private bool _alreadyLaunched;

	[Export] private MeshInstance2D _mesh;
	[Export] private LaunchDirection _ray;
	[Export] private LaunchDirectionVisual _line;

	public void OnCollisionWithItem()
	{
		EmitSignal(SignalName.BallCollidedWithItem);
	}
	
	public override void _UnhandledInput(InputEvent @event)
	{
		if (_alreadyLaunched || _mesh == null || _ray == null || _line == null)
		{
			return;
		}
		
		if (@event is InputEventMouseButton mouseEvent && mouseEvent.ButtonIndex == MouseButton.Left)
		{
			if (!_dragging && mouseEvent.Pressed)
			{
				_dragging = true;
			}
			else
			{
				_dragging = false;

				if ((_mesh.GlobalPosition - GetGlobalMousePosition()).Length() >= CancelRadius)
				{
					LaunchBall(_ray);
				}
				
				_line.ClearPoints();
			}
		}
		else
		{
			if (@event is not InputEventMouseMotion || !_dragging)
			{
				return;
			}
			
			_ray.UpdateRay(MaxRayLength, RayOffsetFromMeshCenter);
			_line.UpdateLine(_ray);
		}
	}

	private void LaunchBall(RayCast2D ray)
	{
		LinearVelocity = ray.TargetPosition / MaxRayLength * Speed;
		_alreadyLaunched = true;
	}

	
}
