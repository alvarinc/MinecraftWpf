using System.Windows.Controls;
using System.Windows.Media.Media3D;

namespace MinecraftWpf.Engine;

public class CameraController
{
    private readonly Player.Player _player;

    public CameraController(Player.Player player)
    {
        _player = player;
    }

    public void Update(Viewport3D viewport)
    {
        if (viewport.Camera is not PerspectiveCamera camera)
            return;

        double yaw =
            _player.Yaw * Math.PI / 180;

        double pitch =
            _player.Pitch * Math.PI / 180;

        Vector3D direction = new(
            Math.Sin(yaw) * Math.Cos(pitch),
            Math.Sin(pitch),
            -Math.Cos(yaw) * Math.Cos(pitch));

        camera.Position = new Point3D(
            _player.Position.X,
            _player.Position.Y + _player.EyeHeight,
            _player.Position.Z);

        camera.LookDirection = direction;

        camera.UpDirection = new Vector3D(0, 1, 0);
    }
}
