
namespace MinecraftWpf.Player;

public class PlayerPhysics
{
    private const double Gravity = 20.0;
    private const double JumpImpulse = 7.2;

    public void Jump(Player player)
    {
        if (!player.IsGrounded)
            return;

        player.VerticalVelocity = JumpImpulse;
        player.IsGrounded = false;
    }

    public void Update(Player player, double dt)
    {
        if (player.IsGrounded)
            return;

        player.VerticalVelocity -= Gravity * dt;

        double nextY =
            player.Position.Y +
            player.VerticalVelocity * dt;

        if (nextY <= 0)
        {
            nextY = 0;
            player.VerticalVelocity = 0;
            player.IsGrounded = true;
        }

        player.Position = new System.Windows.Media.Media3D.Point3D(
            player.Position.X,
            nextY,
            player.Position.Z);
    }
}
