using Godot;

namespace ToyBoxJam2026.Scripts.ResourceGatheringMinigame;

public partial class Resource : Area2D
{
    public void OnBodyEntered(Node body)
    {
        if (body is not ResourceGatheringMinigame.Ball ball)
        {
            return;
        }
        
        ball.OnCollisionWithItem();
        QueueFree();
    }
}