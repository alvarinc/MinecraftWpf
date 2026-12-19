
using System.Windows.Controls;
using System.Windows.Media.Media3D;

namespace MinecraftWpf.NPC;

public class NpcManager
{
    private readonly List<Npc> _npcs = new();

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

    public void Update(double dt)
    {
        foreach (Npc npc in _npcs)
            npc.Update(dt);
    }
}
