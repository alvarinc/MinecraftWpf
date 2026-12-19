
using System.Windows.Media.Media3D;

namespace MinecraftWpf.Player;

public class Player
{
    public Point3D Position { get; set; } =
        new(0, 0, 4);

    public double Yaw { get; set; }

    public double Pitch { get; set; }

    public double VerticalVelocity { get; set; }

    public bool IsGrounded { get; set; } = true;

    public double EyeHeight { get; } = 1.62;

    public double Speed { get; } = 4.5;

    public double Radius { get; } = 0.28;
}
