using System.Collections.Generic;
using Godot;

namespace ToyBoxJam2026.Scripts;

public partial class ResourceSpawner : Node2D
{
	[Export] public PackedScene ItemScene;
	[Export] public int ItemsToSpawn;
	
	public override void _Ready()
	{
		for (int i = 0; i < ItemsToSpawn; i++)
		{
			SpawnItem();
		}
	}

	private void SpawnItem()
	{
		Item item = ItemScene.Instantiate<Item>();
		item.Position = GetRandomPosition();
		AddChild(item);
		
		GD.Print($"Item spawned: {item.Position}");
	}

	private Vector2 GetRandomPosition()
	{
		RandomNumberGenerator rng = new RandomNumberGenerator();

		int randomX = rng.RandiRange(0, GetWindow().Size.X);
		int randomY = rng.RandiRange(0, GetWindow().Size.Y / 3);
		
		return new Vector2(randomX, randomY);
	}
}
