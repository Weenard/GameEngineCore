using System.ComponentModel;

namespace GameEngine;

public struct Point
{
    public double x { get; set; }
    public double y { get; set; }

    public Point(double X, double Y)
    {
        x = X;
        y = Y;
    }
    public static Point operator + (Point a, Point b)
    {
        return new Point(a.x + b.x, a.y + b.y);
    }
}

public class Scene
{
    private List<GameObject> c_objects = new();

    public void AddObject(GameObject obj) => c_objects.Add(obj);
    public bool DeleteObject(GameObject obj)
    {
        if (obj == null)
            return false;

        return c_objects.Remove(obj);
    }
    public void IterateAllObj() { foreach (GameObject obj in c_objects) { obj.Iterate(); } }

    public void CheckCollisions()
    {
        for (int i = 0; i < c_objects.Count; ++i)
        {
            for (int j = i + 1; j < c_objects.Count; ++j)
            {
                
            }
        }
    }
}

public abstract class GameObject
{
    public abstract void Iterate();
}

public class Wall : GameObject
{
    public Point c_point1 { get; set; }
    public Point c_point2 { get; set; }
    public override void Iterate()
    {
        // не знаю что сюда засунуть
    }
}

public class Sharik : GameObject
{
    public Point Coordinates { get; set; }
    public Point Speed { get; set; } // храним скорость как радиус вектор до точки

    public override void Iterate()
    {
        Coordinates += Speed;
    }
}