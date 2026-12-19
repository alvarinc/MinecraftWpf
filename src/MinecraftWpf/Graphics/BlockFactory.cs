
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace MinecraftWpf.Graphics;

public static class BlockFactory
{
    public static GeometryModel3D CreateCube(
        Point3D center,
        double size,
        Color color)
    {
        double h = size / 2;

        Point3D[] points =
        {
            new(center.X-h, center.Y-h, center.Z-h),
            new(center.X+h, center.Y-h, center.Z-h),
            new(center.X+h, center.Y+h, center.Z-h),
            new(center.X-h, center.Y+h, center.Z-h),

            new(center.X-h, center.Y-h, center.Z+h),
            new(center.X+h, center.Y-h, center.Z+h),
            new(center.X+h, center.Y+h, center.Z+h),
            new(center.X-h, center.Y+h, center.Z+h)
        };

        int[] indices =
        {
            0,2,1, 0,3,2,
            4,5,6, 4,6,7,
            0,4,7, 0,7,3,
            1,2,6, 1,6,5,
            3,7,6, 3,6,2,
            0,1,5, 0,5,4
        };

        MeshGeometry3D mesh = new();

        foreach (var point in points)
            mesh.Positions.Add(point);

        foreach (int index in indices)
            mesh.TriangleIndices.Add(index);

        var material = new DiffuseMaterial(
            new SolidColorBrush(color));

        return new GeometryModel3D(mesh, material)
        {
            BackMaterial = material
        };
    }

    public static ModelVisual3D CreateBlock(
        Point3D center,
        double size,
        Color color)
    {
        return new ModelVisual3D
        {
            Content = CreateCube(center, size, color)
        };
    }
}
