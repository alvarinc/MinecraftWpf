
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

    // Rotations des membres
    private readonly AxisAngleRotation3D _leftArmRotation;
    private readonly AxisAngleRotation3D _rightArmRotation;
    private readonly AxisAngleRotation3D _leftLegRotation;
    private readonly AxisAngleRotation3D _rightLegRotation;

    private double _stateTime;
    private double _walkTime;
    private double _walkBlend;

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

        // Rotations initiales des membres
        _leftArmRotation = new AxisAngleRotation3D(
            new Vector3D(1, 0, 0), 0);

        _rightArmRotation = new AxisAngleRotation3D(
            new Vector3D(1, 0, 0), 0);

        _leftLegRotation = new AxisAngleRotation3D(
            new Vector3D(1, 0, 0), 0);

        _rightLegRotation = new AxisAngleRotation3D(
            new Vector3D(1, 0, 0), 0);

        // Bras articulés
        model.Children.Add(CreateLimb(
            -0.42, 1.35, 0,
            0.25, 0.65, 0.25,
            Colors.SaddleBrown,
            _leftArmRotation));

        model.Children.Add(CreateLimb(
            0.42, 1.35, 0,
            0.25, 0.65, 0.25,
            Colors.SaddleBrown,
            _rightArmRotation));

        // Jambes articulées
        model.Children.Add(CreateLimb(
            -0.17, 0.70, 0,
            0.25, 0.70, 0.25,
            Colors.DarkBlue,
            _leftLegRotation));

        model.Children.Add(CreateLimb(
            0.17, 0.70, 0,
            0.25, 0.70, 0.25,
            Colors.DarkBlue,
            _rightLegRotation));

        // Orientation du PNJ
        _yawRotation = new AxisAngleRotation3D(
            new Vector3D(0, 1, 0), 0);

        Transform3DGroup transforms = new();

        transforms.Children.Add(
            new RotateTransform3D(_yawRotation));

        _translation = new TranslateTransform3D(
            start.X, start.Y, start.Z);

        transforms.Children.Add(_translation);

        _root = new ModelVisual3D
        {
            Content = model,
            Transform = transforms
        };
    }

    private static GeometryModel3D CreateLimb(
        double x,
        double pivotY,
        double z,
        double width,
        double height,
        double depth,
        Color color,
        AxisAngleRotation3D rotation)
    {
        var limb = BlockFactory.CreateCube(
            new Point3D(0, -0.5, 0),
            1,
            color);

        Transform3DGroup transforms = new();

        // Dimensions du membre
        transforms.Children.Add(
            new ScaleTransform3D(
                width, height, depth));

        // Rotation autour de l'épaule ou de la hanche
        transforms.Children.Add(
            new RotateTransform3D(rotation));

        // Position du point d'articulation
        transforms.Children.Add(
            new TranslateTransform3D(
                x, pivotY, z));

        limb.Transform = transforms;

        return limb;
    }

    public void Update(double dt)
    {
        _stateTime += dt;

        // Choix d'une nouvelle direction
        if (_stateTime > 3 + _random.NextDouble() * 3)
        {
            _stateTime = 0;

            if (_random.NextDouble() < 0.35)
                _direction = new Vector3D(0, 0, 0);
            else
                _direction = RandomDirection();
        }

        bool isMoving = _direction.Length > 0.001;

        if (isMoving)
        {
            Position = new Point3D(
                Position.X + _direction.X * 1.15 * dt,
                Position.Y,
                Position.Z + _direction.Z * 1.15 * dt);

            // Limites du terrain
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

        // Transition progressive entre marche et repos
        double targetBlend = isMoving ? 1 : 0;

        _walkBlend +=
            (targetBlend - _walkBlend) *
            Math.Min(1, dt * 6);

        if (_walkBlend > 0.001)
        {
            _walkTime += dt * 7;

            double swing =
                Math.Sin(_walkTime) * 30 * _walkBlend;

            // Les bras et les jambes bougent en opposition
            _leftArmRotation.Angle = swing;
            _rightArmRotation.Angle = -swing;

            _leftLegRotation.Angle = -swing;
            _rightLegRotation.Angle = swing;
        }
        else
        {
            _leftArmRotation.Angle = 0;
            _rightArmRotation.Angle = 0;
            _leftLegRotation.Angle = 0;
            _rightLegRotation.Angle = 0;
        }

        // Actualisation de la position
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
