using Godot;

namespace ToyBoxJam2026.Scripts.ResourceGathering;

public partial class Resource : Area2D
{
    public void OnBodyEntered(Node body)
    {
        if (body is not Player ball)
        {
            return;
        }
        
        ball.OnCollisionWithItem();
        QueueFree();
    }
}