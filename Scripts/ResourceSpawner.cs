using System.Collections.Generic;
using Godot;

namespace ToyBoxJam2026.Scripts;

public partial class ResourceSpawner : Node2D
{
	[Export] public int ResourceAmount;
	[Export] public PackedScene Item;

	private List<Item> _items = new List<Item>() { new  Item(),  new  Item(), new  Item(), new  Item() };
	
	public override void _Ready()
	{
		foreach (Item item in _items)
		{
			SpawnItem(item);
		}
	}

	private void SpawnItem(Item item)
	{
		item.Position = GetRandomPosition();
		var instance = Item.Instantiate();
		
		AddChild(instance);
	}

	private Vector2 GetRandomPosition()
	{
		RandomNumberGenerator rng = new RandomNumberGenerator();

		int randomX = rng.RandiRange(-GetWindow().Size.X, GetWindow().Size.X);
		int randomY = rng.RandiRange(-GetWindow().Size.Y, GetWindow().Size.Y);
		
		return new Vector2(randomX, randomY);
	}
}
