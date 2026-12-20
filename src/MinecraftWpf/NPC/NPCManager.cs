
using System.Windows.Controls;
using System.Windows.Media.Media3D;

namespace MinecraftWpf.NPC;

public class NpcManager
{
    private readonly List<Npc> _npcs = new();

    private readonly List<NpcObstacle> _obstacles = new();

    public void CreateInitialNpcs(Viewport3D viewport)
    {
        Random random = new(17);

        Point3D[] positions =
        {
            new(-5, 0, -4),
            new(4, 0, -6),
            new(6, 0, 2),
            new(-6, 0, 5),
            new(1, 0, -8),
            new(-2, 0, -7)
        };

        foreach (Point3D position in positions)
        {
            Npc npc = new(position, random);

            _npcs.Add(npc);
            viewport.Children.Add(npc.Visual);
        }
    }

    public void SetObstacles(
    IEnumerable<NpcObstacle> obstacles)
    {
        _obstacles.Clear();
        _obstacles.AddRange(obstacles);
    }

    public void Update(
        double dt,
        Point3D playerPosition)
    {
        // Copie pour éviter que les positions changent
        // pendant l'énumération.
        Npc[] snapshot = _npcs.ToArray();

        foreach (Npc npc in snapshot)
        {
            npc.Update(
                dt,
                snapshot,
                _obstacles,
                playerPosition);
        }
    }
}
