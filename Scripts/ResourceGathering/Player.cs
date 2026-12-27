using Godot;
using ToyBoxJam2026.Scripts.ResourceGathering.Resources;

namespace ToyBoxJam2026.Scripts.ResourceGathering;

public partial class Player : RigidBody2D
{
	[Signal] public delegate void CollidedWithItemEventHandler(BaseResource baseResource);
	
	[Export] public float Speed;
	[Export] public int MaxRayLength;
	
	private const int CancelRadius = 30;
	private const int RayOffsetFromMeshCenter = 40;
	
	private bool _dragging;
	private bool _alreadyLaunched;

	[Export] private AnimatedSprite2D _animatedSprite;
	[Export] private LaunchDirection _ray;
	[Export] private LaunchDirectionVisual _line;
	
	public void OnCollisionWithItem(BaseResource baseResource)
	{
		EmitSignal(SignalName.CollidedWithItem, baseResource);
	}
	
	public override void _UnhandledInput(InputEvent @event)
	{
		if (_alreadyLaunched || _animatedSprite == null || _ray == null || _line == null)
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

				if ((_animatedSprite.GlobalPosition - GetGlobalMousePosition()).Length() >= CancelRadius)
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
