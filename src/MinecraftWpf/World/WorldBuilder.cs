
using MinecraftWpf.Graphics;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace MinecraftWpf.World;

public class WorldBuilder
{
    public List<(double X, double Z)> Obstacles { get; } = new();

    public void Build(Viewport3D viewport)
    {
        for (int x = -12; x <= 12; x++)
        {
            for (int z = -12; z <= 12; z++)
            {
                Color color = (x + z) % 2 == 0
                    ? Color.FromRgb(92, 155, 67)
                    : Color.FromRgb(83, 145, 61);

                viewport.Children.Add(
                    BlockFactory.CreateBlock(
                        new Point3D(x, -0.5, z),
                        1,
                        color));
            }
        }

        var positions = new[]
        {
            (-3.0, -2.0),
            (3.0, -3.0),
            (5.0, 5.0),
            (-7.0, 1.0),
            (1.0, 7.0),
            (7.0, -5.0)
        };

        foreach (var (x, z) in positions)
        {
            Obstacles.Add((x, z));

            viewport.Children.Add(
                BlockFactory.CreateBlock(
                    new Point3D(x, 0.5, z),
                    1,
                    Color.FromRgb(130, 93, 58)));
        }
    }
}
