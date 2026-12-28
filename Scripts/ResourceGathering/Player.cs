using Godot;
using ToyBoxJam2026.Scripts.ResourceGathering.Resources;

namespace ToyBoxJam2026.Scripts.ResourceGathering;

public partial class Player : RigidBody2D
{
	[Signal] public delegate void CollidedWithItemEventHandler(BaseResource baseResource);
	[Signal] public delegate void ResourceGatheringFinishedEventHandler();
	
	[Export] public float Speed;
	[Export] public int MaxRayLength;
	
	private const int CancelRadius = 30;
	private const int RayOffsetFromMeshCenter = 40;

	private const float StopVelocityThreshold = 3.0f;
	private const float WaitFromLaunchTime = 0.1f;

	private float _timePassed;
	private bool _dragging;
	private bool _alreadyLaunched;
	private bool _moveFinished;

	[Export] private AnimatedSprite2D _playerSprite;
	[Export] private AnimatedSprite2D _playerOutline;
	
	[Export] private LaunchDirection _direction;
	[Export] private LaunchDirectionVisual _line;

	[Export] private AudioStream _collisionSound;

	public override void _Ready()
	{
		PlayIdleAnimation();
	}

	public override void _PhysicsProcess(double delta)
	{
		if (!_alreadyLaunched || _moveFinished)
		{
			return;
		}
		
		_timePassed += (float)delta;

		if (_timePassed < WaitFromLaunchTime)
		{
			return;
		}

		if (LinearVelocity.Length() <= StopVelocityThreshold)
		{
			LinearVelocity = Vector2.Zero;
			_moveFinished = true;
			PlayIdleAnimation();
			EmitSignal(SignalName.ResourceGatheringFinished);
		}
	}
	
	public override void _UnhandledInput(InputEvent @event)
	{
		if (_alreadyLaunched || _playerSprite == null || _direction == null || _line == null)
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

				if ((_playerSprite.GlobalPosition - GetGlobalMousePosition()).Length() >= CancelRadius)
				{
					LaunchPlayer(_direction);
					PlayRunningAnimation();
					_alreadyLaunched = true;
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
			
			_direction.UpdateRay(MaxRayLength, RayOffsetFromMeshCenter);
			_line.UpdateLine(_direction);
		}
	}

	public void OnCollisionWithItem(BaseResource baseResource)
	{
		EmitSignal(SignalName.CollidedWithItem, baseResource);
	}

	public void OnPlayerBodyEntered(Node body)
	{
		if (body is not TileMapLayer tileMapLayer)
		{
			return;
		}
		
		PlayOneShotSound();
	}

	private void LaunchPlayer(RayCast2D direction)
	{
		LinearVelocity = direction.TargetPosition / MaxRayLength * Speed;
	}
	
	private void PlayIdleAnimation()
	{
		_playerSprite.Play("Idle");
		_playerOutline.Play("Idle");
	}

	private void PlayRunningAnimation()
	{
		_playerSprite.Play("Running");
		_playerOutline.Play("Running");
	}

	private void PlayOneShotSound()
	{
		var sfx = new AudioStreamPlayer
		{
			Stream = _collisionSound,
			VolumeDb = 5,
			PitchScale = (float)GD.RandRange(0.9, 1.1)
		};
		
		GetTree().CurrentScene.AddChild(sfx);
		sfx.Finished += sfx.QueueFree;
		sfx.Play();
	}
}
