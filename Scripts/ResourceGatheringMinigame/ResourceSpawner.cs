using Godot;

namespace ToyBoxJam2026.Scripts.ResourceGatheringMinigame;

public partial class ResourceSpawner : Node2D
{
	[Export] public PackedScene ItemScene;
	[Export] public int ItemsToSpawn;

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
		Resource item = ItemScene.Instantiate<Resource>();
		item.Position = GetRandomPosition();
		AddChild(item);
	}

	private Vector2 GetRandomPosition()
	{
		RandomNumberGenerator rng = new RandomNumberGenerator();

		int randomX = rng.RandiRange(ItemRadius, GetWindow().Size.X - ItemRadius);
		int randomY = rng.RandiRange(ItemRadius, GetWindow().Size.Y / 2);
		
		return new Vector2(randomX, randomY);
	}
}
