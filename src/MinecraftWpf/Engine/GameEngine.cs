using MinecraftWpf.NPC;
using MinecraftWpf.Player;
using MinecraftWpf.World;
using System.Diagnostics;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Threading;

namespace MinecraftWpf.Engine;

public class GameEngine : IDisposable
{
    private readonly Viewport3D _viewport;
    private readonly Action<string> _status;

    private readonly DispatcherTimer _timer;
    private readonly Stopwatch _clock = Stopwatch.StartNew();

    private readonly HashSet<Key> _keys = new();

    private readonly Player.Player _player = new();
    private readonly PlayerPhysics _physics = new();

    private readonly CameraController _camera;
    private readonly NpcManager _npcManager = new();
    private readonly WorldBuilder _world = new();
    private readonly PlayerArmsController _arms = new();

    private TimeSpan _lastFrame;

    public GameEngine(
        Viewport3D viewport,
        Action<string> status)
    {
        _viewport = viewport;
        _status = status;

        _camera = new CameraController(_player);

        SetupScene();

        _timer = new DispatcherTimer(
            DispatcherPriority.Render)
        {
            Interval = TimeSpan.FromMilliseconds(16)
        };

        _timer.Tick += (_, _) => Tick();
    }

    public void Start()
    {
        _lastFrame = _clock.Elapsed;
        _timer.Start();
    }

    public void SetKey(Key key, bool pressed)
    {
        if (pressed)
            _keys.Add(key);
        else
            _keys.Remove(key);

        if (pressed && key == Key.Space)
            _physics.Jump(_player);
    }

    public void Look(double dx, double dy)
    {
        const double sensitivity = 0.18;

        _player.Yaw += dx * sensitivity;

        _player.Pitch = Math.Clamp(
            _player.Pitch - dy * sensitivity,
            -85,
            85);

        _camera.Update(_viewport);
    }

    private void SetupScene()
    {
        _viewport.Children.Clear();

        PerspectiveCamera camera = new()
        {
            Position = new Point3D(0, 1.62, 4),
            LookDirection = new Vector3D(0, 0, -1),
            UpDirection = new Vector3D(0, 1, 0),
            FieldOfView = 75,
            NearPlaneDistance = 0.05,
            FarPlaneDistance = 250
        };

        _viewport.Camera = camera;

        Model3DGroup lights = new();

        lights.Children.Add(
            new AmbientLight(
                Color.FromRgb(145, 145, 145)));

        lights.Children.Add(
            new DirectionalLight(
                Colors.White,
                new Vector3D(-1, -2, -1)));

        _viewport.Children.Add(
            new ModelVisual3D { Content = lights });

        _world.Build(_viewport);

        _npcManager.SetObstacles(_world.Obstacles.Select(o => new NpcObstacle(o.X, o.Z)));

        _npcManager.CreateInitialNpcs(_viewport);

        _viewport.Children.Add(_arms.Visual);

        _camera.Update(_viewport);
    }

    private void Tick()
    {
        TimeSpan now = _clock.Elapsed;

        double dt = Math.Clamp(
            (now - _lastFrame).TotalSeconds,
            0,
            0.05);

        _lastFrame = now;

        UpdateMovement(dt);

        _physics.Update(_player, dt);

        _npcManager.Update(dt, _player.Position);

        _camera.Update(_viewport);

        if (_viewport.Camera is PerspectiveCamera camera)
        {
            bool isMoving =
                _keys.Contains(Key.Up) ||
                _keys.Contains(Key.Down) ||
                _keys.Contains(Key.Left) ||
                _keys.Contains(Key.Right);

            _arms.Update(
                dt,
                isMoving,
                _player.IsGrounded,
                _player.VerticalVelocity,
                camera);
        }

        _status(
            $"Position : {_player.Position.X:0.0}, " +
            $"{_player.Position.Y:0.0}, " +
            $"{_player.Position.Z:0.0} | PNJ : 6");
    }

    private void UpdateMovement(double dt)
    {
        double forwardInput = 0;
        double strafeInput = 0;

        if (_keys.Contains(Key.Up) || _keys.Contains(Key.Z))
            forwardInput += 1;

        if (_keys.Contains(Key.Down) || _keys.Contains(Key.S))
            forwardInput -= 1;

        if (_keys.Contains(Key.Right) || _keys.Contains(Key.D))
            strafeInput += 1;

        if (_keys.Contains(Key.Left) || _keys.Contains(Key.Q))
            strafeInput -= 1;

        if (forwardInput == 0 && strafeInput == 0)
            return;

        double yaw = _player.Yaw * Math.PI / 180;

        Vector3D forward = new(
            Math.Sin(yaw),
            0,
            -Math.Cos(yaw));

        Vector3D right = new(
            Math.Cos(yaw),
            0,
            Math.Sin(yaw));

        Vector3D move =
            forward * forwardInput +
            right * strafeInput;

        if (move.Length > 1)
            move.Normalize();

        double nextX =
            _player.Position.X +
            move.X * _player.Speed * dt;

        double nextZ =
            _player.Position.Z +
            move.Z * _player.Speed * dt;

        if (!Collides(nextX, _player.Position.Z))
        {
            _player.Position = new Point3D(
                nextX,
                _player.Position.Y,
                _player.Position.Z);
        }

        if (!Collides(_player.Position.X, nextZ))
        {
            _player.Position = new Point3D(
                _player.Position.X,
                _player.Position.Y,
                nextZ);
        }
    }

    private bool Collides(double x, double z)
    {
        foreach (var (bx, bz) in _world.Obstacles)
        {
            if (Math.Abs(x - bx) <
                    0.5 + _player.Radius &&
                Math.Abs(z - bz) <
                    0.5 + _player.Radius)
                return true;
        }

        return Math.Abs(x) > 11.4 ||
               Math.Abs(z) > 11.4;
    }

    public void Dispose()
    {
        _timer.Stop();
    }
}
