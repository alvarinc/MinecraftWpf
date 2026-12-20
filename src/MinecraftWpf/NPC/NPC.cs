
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

    private double _pauseTime;
    private double _decisionTime;
    private bool _isObservingPlayer;

    private const double MoveSpeed = 1.15;
    private const double AvoidanceDistance = 1.15;
    private const double NpcSeparation = 0.85;
    private const double NpcRadius = 0.32;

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
                new Point3D(-0.18, 1.78, 0.31),
                0.07,
                Colors.Black));

        model.Children.Add(
            BlockFactory.CreateCube(
                new Point3D(0.18, 1.78, 0.31),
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


    public void Update(
        double dt,
        IReadOnlyList<Npc> others,
        IReadOnlyList<NpcObstacle> obstacles,
        Point3D playerPosition)
    {
        _stateTime += dt;
        _decisionTime -= dt;

        double dx = playerPosition.X - Position.X;
        double dz = playerPosition.Z - Position.Z;

        double playerDistance = Math.Sqrt(dx * dx + dz * dz);

        // Observer le joueur lorsqu'il est proche
        if (playerDistance < 3.5)
        {
            _isObservingPlayer = true;

            _direction = new Vector3D(0, 0, 0);

            _yawRotation.Angle =
                Math.Atan2(dx, dz) * 180 / Math.PI;
        }
        else
        {
            _isObservingPlayer = false;
        }

        // Décision autonome : marcher ou faire une pause
        if (!_isObservingPlayer && _decisionTime <= 0)
        {
            _decisionTime = 2.5 + _random.NextDouble() * 3;

            if (_random.NextDouble() < 0.25)
            {
                _direction = new Vector3D(0, 0, 0);
            }
            else
            {
                _direction = RandomDirection();
            }
        }

        if (!_isObservingPlayer && _direction.Length > 0.001)
        {
            Vector3D direction = FindSafeDirection(
                others,
                obstacles);

            if (direction.Length > 0.001)
            {
                _direction = direction;

                Position = new Point3D(
                    Position.X + direction.X * MoveSpeed * dt,
                    Position.Y,
                    Position.Z + direction.Z * MoveSpeed * dt);

                _yawRotation.Angle =
                    Math.Atan2(direction.X, direction.Z)
                    * 180 / Math.PI;
            }
            else
            {
                _direction = new Vector3D(0, 0, 0);
                _decisionTime = 0;
            }
        }

        // Animation progressive
        bool moving = !_isObservingPlayer &&
                      _direction.Length > 0.001;

        double targetBlend = moving ? 1 : 0;

        _walkBlend +=
            (targetBlend - _walkBlend) *
            Math.Min(1, dt * 6);

        if (_walkBlend > 0.001)
        {
            _walkTime += dt * 7;

            double swing =
                Math.Sin(_walkTime) * 30 * _walkBlend;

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

        _translation.OffsetX = Position.X;
        _translation.OffsetY = Position.Y;
        _translation.OffsetZ = Position.Z;
    }


    private Vector3D FindSafeDirection(
        IReadOnlyList<Npc> others,
        IReadOnlyList<NpcObstacle> obstacles)
    {
        double currentAngle = Math.Atan2(
            _direction.X,
            _direction.Z);

        double[] angleOffsets =
        {
        0,
        0.52, -0.52,
        1.05, -1.05,
        1.57, -1.57,
        2.10, -2.10,
        Math.PI
    };

        double bestScore = double.MaxValue;
        Vector3D bestDirection = new(0, 0, 0);

        const double lookAhead = 1.15;

        foreach (double offset in angleOffsets)
        {
            double angle = currentAngle + offset;

            Vector3D candidate = new(
                Math.Sin(angle),
                0,
                Math.Cos(angle));

            double nextX =
                Position.X + candidate.X * lookAhead;

            double nextZ =
                Position.Z + candidate.Z * lookAhead;

            // Limites du monde
            if (Math.Abs(nextX) > 9 ||
                Math.Abs(nextZ) > 9)
                continue;

            bool blocked = false;

            // Vérification des blocs
            foreach (var obstacle in obstacles)
            {
                double nearestX = Math.Clamp(
                    nextX,
                    obstacle.X - obstacle.HalfWidth,
                    obstacle.X + obstacle.HalfWidth);

                double nearestZ = Math.Clamp(
                    nextZ,
                    obstacle.Z - obstacle.HalfDepth,
                    obstacle.Z + obstacle.HalfDepth);

                double ox = nextX - nearestX;
                double oz = nextZ - nearestZ;

                if (ox * ox + oz * oz <
                    NpcRadius * NpcRadius)
                {
                    blocked = true;
                    break;
                }
            }

            if (blocked)
                continue;

            // Vérification des autres PNJ
            foreach (Npc other in others)
            {
                if (ReferenceEquals(other, this))
                    continue;

                double nx = nextX - other.Position.X;
                double nz = nextZ - other.Position.Z;

                if (nx * nx + nz * nz <
                    NpcSeparation * NpcSeparation)
                {
                    blocked = true;
                    break;
                }
            }

            if (blocked)
                continue;

            // Privilégier la direction la moins déviée
            double score = Math.Abs(offset);

            if (score < bestScore)
            {
                bestScore = score;
                bestDirection = candidate;
            }
        }

        return bestDirection;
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
