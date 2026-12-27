using Godot;
using Vector2 = Godot.Vector2;

namespace ToyBoxJam2026.Scripts;

public partial class Ball : RigidBody2D
{
	[Signal] public delegate void BallCollidedWithItemEventHandler();
	
	[Export] public float Speed = 3500;
	[Export] public float MaxRayLength = 100f;
	
	private const int CancelRadius = 30;
	private const int RayOffsetFromMeshCenter = 40;
	
	private bool _dragging;
	private bool _alreadyLaunched;

	[Export] private MeshInstance2D _mesh;
	[Export] private RayCast2D _ray;
	[Export] private Line2D _line;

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
			
			UpdateRay();
			UpdateLine();
		}
	}

	private void LaunchBall(RayCast2D ray)
	{
		LinearVelocity = ray.TargetPosition / MaxRayLength * Speed;
		_alreadyLaunched = true;
	}

	private void UpdateRay()
	{
		Vector2 normalizedLocalMousePosition = ToLocal(GetGlobalMousePosition()).Normalized();
		float localMousePositionLength = ToLocal(GetGlobalMousePosition()).Length() >= MaxRayLength 
			? MaxRayLength 
			: ToLocal(GetGlobalMousePosition()).Length();
				
		_ray.Position = normalizedLocalMousePosition * RayOffsetFromMeshCenter * -1;
		_ray.TargetPosition = localMousePositionLength * normalizedLocalMousePosition * -1;
	}

	private void UpdateLine()
	{
		_line.ClearPoints();
				
		_line.AddPoint(_line.ToLocal(_ray.ToGlobal(Vector2.Zero)));
		_line.AddPoint(_line.ToLocal(_ray.ToGlobal(_ray.TargetPosition)));
	}
}
