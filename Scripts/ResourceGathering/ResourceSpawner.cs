using Godot;

namespace ToyBoxJam2026.Scripts.ResourceGathering;

public partial class ResourceSpawner : Node2D
{
	[Export] public PackedScene WoodScene;
	[Export] public PackedScene FoodScene;
	[Export] public PackedScene IronScene;
	
	[Export] public int WoodToSpawn;
	[Export] public int FoodToSpawn;
	[Export] public int IronToSpawn;
	
	private const int BorderLength = 80;
	private const int ItemRadius = 45;
	
	public override void _Ready()
	{
		for (int i = 0; i < WoodToSpawn; i++)
		{
			SpawnWood();
		}
		for (int i = 0; i < FoodToSpawn; i++)
		{
			SpawnFood();
		}
		for (int i = 0; i < IronToSpawn; i++)
		{
			SpawnIron();
		}
	}

	private void SpawnWood()
	{
		Resources.WoodResource wood = WoodScene.Instantiate<Resources.WoodResource>();
		wood.Position = GetRandomPosition();
		AddChild(wood);
	}

	public void SpawnFood()
	{
		Resources.FoodResource food = FoodScene.Instantiate<Resources.FoodResource>();
		food.Position = GetRandomPosition();
		AddChild(food);
	}

	public void SpawnIron()
	{
		Resources.IronResource iron = IronScene.Instantiate<Resources.IronResource>();
		iron.Position = GetRandomPosition();
		AddChild(iron);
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
