using Godot;

namespace ToyBoxJam2026.Scripts.ResourceGathering;

public partial class ResourceSpawner : Node2D
{
	[Export] public PackedScene ItemScene;
	[Export] public int ItemsToSpawn;
	[Export] public int BorderLength;

	private const int ItemRadius = 20;
	
	public override void _Ready()
	{
		for (int i = 0; i < ItemsToSpawn; i++)
		{
			SpawnItem();
		}
	}

	private void SpawnItem()
	{
		Resources.BaseResource item = ItemScene.Instantiate<Resources.BaseResource>();
		item.Position = GetRandomPosition();
		AddChild(item);
	}

	private Vector2 GetRandomPosition()
	{
		RandomNumberGenerator rng = new RandomNumberGenerator();
		int offset = ItemRadius +  BorderLength;
		
		int randomX = rng.RandiRange(offset, GetWindow().Size.X - offset);
		int randomY = rng.RandiRange(offset, GetWindow().Size.Y / 2);
		
		return new Vector2(randomX, randomY);
	}
}
