
namespace MinecraftWpf.NPC;

public readonly record struct NpcObstacle(
    double X,
    double Z,
    double HalfWidth = 0.5,
    double HalfDepth = 0.5);
