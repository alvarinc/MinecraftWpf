
using System.Windows.Media;
using System.Windows.Media.Media3D;
using MinecraftWpf.Graphics;

namespace MinecraftWpf.NPC;

public class Npc
{
    private readonly ModelVisual3D _root;
    private readonly TranslateTransform3D _translation;
    private readonly AxisAngleRotation3D _yawRotation;
    private readonly Random _random;

    private double _stateTime;
    private Vector3D _direction;

    public Point3D Position { get; private set; }

    public ModelVisual3D Visual => _root;

    public Npc(Point3D start, Random random)
    {
        Position = start;
        _random = random;

        _direction = RandomDirection();

        Model3DGroup model = new();

        // Corps
        model.Children.Add(
            BlockFactory.CreateCube(
                new Point3D(0, 1.05, 0),
                0.65,
                Colors.SaddleBrown));

        // Tête
        model.Children.Add(
            BlockFactory.CreateCube(
                new Point3D(0, 1.72, 0),
                0.58,
                Colors.PeachPuff));

        // Yeux
        model.Children.Add(
            BlockFactory.CreateCube(
                new Point3D(-0.18, 1.78, -0.30),
                0.07,
                Colors.Black));

        model.Children.Add(
            BlockFactory.CreateCube(
                new Point3D(0.18, 1.78, -0.30),
                0.07,
                Colors.Black));

        // Jambes
        model.Children.Add(
            BlockFactory.CreateCube(
                new Point3D(-0.17, 0.35, 0),
                0.25,
                Colors.DarkBlue));

        model.Children.Add(
            BlockFactory.CreateCube(
                new Point3D(0.17, 0.35, 0),
                0.25,
                Colors.DarkBlue));

        _yawRotation = new AxisAngleRotation3D(
            new Vector3D(0, 1, 0), 0);

        RotateTransform3D rotation =
            new(_yawRotation);

        _translation = new TranslateTransform3D(
            start.X, start.Y, start.Z);

        Transform3DGroup transforms = new();

        transforms.Children.Add(rotation);
        transforms.Children.Add(_translation);

        _root = new ModelVisual3D
        {
            Content = model,
            Transform = transforms
        };
    }

    public void Update(double dt)
    {
        _stateTime += dt;

        // Changement périodique de comportement
        if (_stateTime > 3 + _random.NextDouble() * 3)
        {
            _stateTime = 0;

            if (_random.NextDouble() < 0.35)
                _direction = new Vector3D(0, 0, 0);
            else
                _direction = RandomDirection();
        }

        if (_direction.Length > 0)
        {
            Position = new Point3D(
                Position.X + _direction.X * 1.15 * dt,
                Position.Y,
                Position.Z + _direction.Z * 1.15 * dt);

            // Limites de déplacement
            if (Math.Abs(Position.X) > 9 ||
                Math.Abs(Position.Z) > 9)
            {
                _direction = new Vector3D(
                    -Position.X, 0, -Position.Z);

                _direction.Normalize();
            }

            _yawRotation.Angle =
                Math.Atan2(
                    _direction.X,
                    _direction.Z) * 180 / Math.PI;
        }

        _translation.OffsetX = Position.X;
        _translation.OffsetY = Position.Y;
        _translation.OffsetZ = Position.Z;
    }

    private Vector3D RandomDirection()
    {
        double angle =
            _random.NextDouble() * Math.PI * 2;

        return new Vector3D(
            Math.Cos(angle),
            0,
            Math.Sin(angle));
    }
}
