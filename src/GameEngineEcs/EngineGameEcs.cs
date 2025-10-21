using GeomLib;
using GameEngine;
using Leopotam.EcsLite;
namespace GameEngineEcs;

public class Game
{

    private EcsWorld c_world;
    private EcsSystems c_systems;

    public void Init()
    {
        c_world = new EcsWorld();
        c_systems = new EcsSystems(c_world);
        c_systems
            .Add(new MovementSystem())
            .Add(new CollisionSystem());
        c_systems.Init();
    }

    public void InitFromScene(Scene scene)
    {
        c_world = new EcsWorld();
        c_systems = new EcsSystems(c_world);
        c_systems
            .Add(new MovementSystem())
            .Add(new CollisionSystem());

        var PositionPool = c_world.GetPool<PositionComponent>();
        var TransformPool = c_world.GetPool<TransformComponent>();
        var VelocityPool = c_world.GetPool<VelocityComponent>();
        var RadiusPool = c_world.GetPool<RadiusComponent>();

        foreach (GameObject obj in scene.Objects)
        {
            var entity = c_world.NewEntity();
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
            if (obj.HasRadius())
            {
                ref var radius = ref RadiusPool.Add(entity);
                radius.value = obj.GetRadius();
            }    
        }
        c_systems.Init();
    }

    public void RunAll() => c_systems.Run();
}

public class MovementSystem : IEcsRunSystem
{
    public void Run(IEcsSystems systems)
    {
        EcsWorld world = systems.GetWorld();

        var PositionPool = world.GetPool<PositionComponent>();
        var VelocityPool = world.GetPool<VelocityComponent>();

        foreach (int entity in world.Filter<PositionComponent>().Inc<VelocityComponent>().End())
        {
            ref var position = ref PositionPool.Get(entity);
            ref var velocity = ref VelocityPool.Get(entity);

            position.prev_value = position.value;
            position.value += velocity.value;

            // Console.WriteLine($"Just iterated to position ({position.value.x}, {position.value.y}) before any bounce");
        }
    }
}

public class CollisionSystem : IEcsRunSystem
{
    public void Run(IEcsSystems systems)
    {
        ConsoleColor originalColor = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.DarkGray;
        EcsWorld world = systems.GetWorld();
        bool collided;
        List <Collision> collision_list = new();
        Collision fitting_collision = new Collision();

        var PositionPool = world.GetPool<PositionComponent>();
        var VelocityPool = world.GetPool<VelocityComponent>();
        var TransformPool = world.GetPool<TransformComponent>();
        var RadiusPool = world.GetPool<RadiusComponent>();

        foreach (int entity in world.Filter<PositionComponent>()
            .Inc<VelocityComponent>()
            .Inc<RadiusComponent>()
            .End())
        {
            ref var velocity = ref VelocityPool.Get(entity);
            ref var position = ref PositionPool.Get(entity);
            ref var radius = ref RadiusPool.Get(entity);

            do
            {
                Line fly_path = new Line(position.prev_value, position.value);
                double path_len = fly_path.Length();
                if (path_len <= 1e-9)
                    break;

                double shortest_flight_before_coll = path_len;
                fitting_collision = new Collision();
                collided = false;

                foreach (int entity_static in world.Filter<TransformComponent>().End())
                {
                    ref var transform = ref TransformPool.Get(entity_static);

                    double dist_to_line = position.value.DistanceToLine(transform.value);
                    Point? intersection = Line.FindIntersection(fly_path, transform.value);

                    double sinus = fly_path.ToVector().FindSin(transform.value.ToVector());
                    if (sinus <= 1e-9)
                        continue;

                    if (dist_to_line <= radius.value)
                    {
                        double backtrack;

                        if (intersection == null)
                            backtrack = (radius.value - dist_to_line) / sinus;
                        else
                            backtrack = (radius.value + dist_to_line) / sinus;

                        Vector backtrack_vector = -fly_path.ToVector() * (backtrack / path_len);
                        Point reflection_position = position.value + backtrack_vector;

                        collision_list.Add(new Collision
                        {
                            new_position = reflection_position + (-backtrack_vector).Reflect(transform.value.ToVector()),
                            resulting_speed = velocity.value.Reflect(transform.value.ToVector()),
                            collision_point = reflection_position
                        }
                        );
                        collided = true;
                    }
                    else if (intersection != null)
                    {
                        Console.WriteLine($"Intersection candidate spotted at ({intersection.Value.x}, {intersection.Value.y})");
                        double backtrack = radius.value / sinus + Point.DistanceToPoint(intersection.Value, position.value);

                        Vector backtrack_vector = -fly_path.ToVector() * (backtrack / path_len);
                        Point reflection_position = position.value + backtrack_vector;
                        Console.WriteLine($"Calculated reflection position candidate: ({reflection_position.x}, {reflection_position.y})");

                        collision_list.Add(new Collision
                        {
                            new_position = reflection_position + (-backtrack_vector).Reflect(transform.value.ToVector()),
                            resulting_speed = velocity.value.Reflect(transform.value.ToVector()),
                            collision_point = reflection_position
                        }
                        );
                        collided = true;
                    }
                }
                if (collision_list.Count == 0)
                    break;
                foreach (Collision collision in collision_list)
                {
                    if (Point.DistanceToPoint(collision.collision_point, position.prev_value) <= shortest_flight_before_coll)
                    {
                        shortest_flight_before_coll = Point.DistanceToPoint(collision.collision_point, position.prev_value);
                        fitting_collision = collision;
                    }
                }
                Console.WriteLine($"Chose best candidate for reflection position: ({fitting_collision.collision_point.x}, {fitting_collision.collision_point.y})");
                position.value = fitting_collision.new_position;
                position.prev_value = fitting_collision.collision_point;
                velocity.value = fitting_collision.resulting_speed;
                collision_list.Clear();
            } while (collided == true);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Just iterated to position ({position.value.x}, {position.value.y})");
            Console.ForegroundColor = originalColor;
        }
    }
}
public struct PositionComponent
{
    public Point value;
    public Point prev_value;

    public PositionComponent(Point point) { value = point; }
    public PositionComponent(double x, double y) { value = new Point(x, y); }
}

public struct RadiusComponent
{
    public double value;

    public RadiusComponent(double num) { value = num; }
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

public struct Collision
{
    public Point collision_point;
    public Point new_position;
    public Vector resulting_speed;

    public Collision(Point Collision_point, Point New_position, Vector Resulting_speed)
    {
        collision_point = Collision_point;
        new_position = New_position;
        resulting_speed = Resulting_speed;
    }
}