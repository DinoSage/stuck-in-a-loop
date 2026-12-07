using UnityEngine;

public record SlashProps
{
    public Vector3 Position { get; set; } = Vector2.zero;
    public Vector3 Direction { get; set; } = Vector2.up;
    public float Speed { get; set; } = 1f;
    public float Angle { get; set; } = 18f;
    public float Delay { get; set; } = 0.5f;
}
