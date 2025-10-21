using GeomLib;
using GameEngine;
using Leopotam.EcsLite;
namespace GameEngineEcs;



public struct PositionComponent
{
    public Point value;

    public PositionComponent(Point point) { value = point; }
    public PositionComponent(double x, double y) { value = new Point(x, y); }
}

public struct VelocityComponent
{
    public Vector value;

    public VelocityComponent(Vector vector) { value = vector; }
    public VelocityComponent(double x, double y) { value = new Vector(x, y); }
}

public struct TransformComponent
{
    public Line value;

    public TransformComponent(Line line) { value = line; }
    public TransformComponent(Point a, Point b) { value = new Line(a, b); }
}

public class SceneEcsManager
{
    public static void PushScene(EcsWorld world, Scene scene)
    {
        var PositionPool = world.GetPool<PositionComponent>();
        var TransformPool = world.GetPool<TransformComponent>();
        var VelocityPool = world.GetPool<VelocityComponent>();

        foreach (GameObject obj in scene.Objects)
        {
            var entity = world.NewEntity();
            if (obj.HasPosition())
            {
                ref var position = ref PositionPool.Add(entity);
                position.value = obj.GetPosition();
            }
            if (obj.HasTransform())
            {
                ref var transform = ref TransformPool.Add(entity);
                transform.value = obj.GetTransform();
            }
            if (obj.HasVelocity())
            {
                ref var velocity = ref VelocityPool.Add(entity);
                velocity.value = obj.GetVelocity();
            }
        }
    }
}