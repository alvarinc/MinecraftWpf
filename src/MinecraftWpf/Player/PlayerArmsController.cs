
using System.Windows.Media;
using System.Windows.Media.Media3D;
using MinecraftWpf.Graphics;

namespace MinecraftWpf.Player;

public sealed class PlayerArmsController
{
    private readonly ModelVisual3D _armsRoot;

    private readonly AxisAngleRotation3D _leftRotation;
    private readonly AxisAngleRotation3D _rightRotation;

    private double _walkTime;

    public PlayerArmsController()
    {
        _armsRoot = new ModelVisual3D();

        // Bras gauche
        _leftRotation = new AxisAngleRotation3D(
            new Vector3D(1, 0, 0), 0);

        // Bras droit
        _rightRotation = new AxisAngleRotation3D(
            new Vector3D(1, 0, 0), 0);

        _armsRoot.Children.Add(
            CreateArm(-0.38, _leftRotation));

        _armsRoot.Children.Add(
            CreateArm(0.38, _rightRotation));
    }




    private ModelVisual3D CreateArm(
        double x,
        AxisAngleRotation3D rotation)
    {
        var arm = BlockFactory.CreateCube(
            new Point3D(0, -0.25, 0),
            1,
            Color.FromRgb(190, 135, 95));

        // Bras plus fins et plus courts
        var scale = new ScaleTransform3D(
            0.11, 0.32, 0.11);

        var rotate = new RotateTransform3D(rotation);

        // Positionnement en bas de l'écran
        var translate = new TranslateTransform3D(
            x, -0.42, 0.85);

        var transforms = new Transform3DGroup();

        transforms.Children.Add(scale);
        transforms.Children.Add(rotate);
        transforms.Children.Add(translate);

        return new ModelVisual3D
        {
            Content = arm,
            Transform = transforms
        };
    }




    public ModelVisual3D Visual => _armsRoot;

    public void Update(
        double dt,
        bool isMoving,
        bool isGrounded,
        double verticalVelocity,
        PerspectiveCamera camera)
    {
        if (isMoving && isGrounded)
            _walkTime += dt * 9;

        double leftAngle = 0;
        double rightAngle = 0;

        if (isMoving && isGrounded)
        {
            double swing = Math.Sin(_walkTime) * 22;

            leftAngle = swing;
            rightAngle = -swing;
        }

        // Animation de saut et de chute
        if (!isGrounded)
        {
            double jumpFactor = Math.Clamp(
                verticalVelocity / 7.2,
                -1,
                1);

            leftAngle += -25 * jumpFactor;
            rightAngle += -25 * jumpFactor;
        }

        _leftRotation.Angle = leftAngle;
        _rightRotation.Angle = rightAngle;

        UpdateCameraTransform(camera);
    }


    private void UpdateCameraTransform(
        PerspectiveCamera camera)
    {
        Vector3D forward = camera.LookDirection;
        forward.Normalize();

        Vector3D right = Vector3D.CrossProduct(
            forward,
            camera.UpDirection);

        right.Normalize();

        Vector3D up = Vector3D.CrossProduct(
            right,
            forward);

        up.Normalize();

        // IMPORTANT :
        // Les bras doivent être placés DEVANT la caméra.
        // On utilise forward et non backward.

        Matrix3D matrix = new Matrix3D(
            right.X, right.Y, right.Z, 0,
            up.X, up.Y, up.Z, 0,
            forward.X, forward.Y, forward.Z, 0,
            camera.Position.X,
            camera.Position.Y,
            camera.Position.Z,
            1);

        _armsRoot.Transform =
            new MatrixTransform3D(matrix);
    }

}
