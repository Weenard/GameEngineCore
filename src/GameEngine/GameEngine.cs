using GeomLib;
using System.Diagnostics.Tracing;

namespace GameEngine;

public class Scene
{
    private List<GameObject> c_objects = new();

    public Scene AddObject(GameObject obj)
    {
        c_objects.Add(obj);
        return this;
    }

    public bool DeleteObject(GameObject obj)
    {
        if (obj == null)
            return false;

        return c_objects.Remove(obj);
    }

    public IEnumerable<GameObject> Objects => c_objects;

    public void IterateAllObj() { foreach (GameObject obj in c_objects) { obj.Iterate(); } }
}

public class Wall : GameObject
{
    public Line c_line { get; set; }

    public override bool HasTransform()
        => true;

public override Line GetTransform()
        => c_line;

    public Line GetLine() => c_line;

    public override void Iterate()
    {
        Console.WriteLine("I am a silly wall :D");
    }
}

public class Sharik : GameObject
{
    public Point c_coordinates { get; set; }
    public Vector c_speed { get; set; }
    public double c_radius {  get; set; }

    public override bool HasPosition()
        => true;

    public override bool HasVelocity()
        => true;

    public override bool HasRadius()
        => true;

    public override Vector GetVelocity()
        => c_speed;

    public override Point GetPosition()
        => c_coordinates;

    public override double GetRadius()
        => c_radius;

    public override void Iterate()
    {
        c_coordinates += c_speed;
    }
}

public abstract class GameObject
{
    public abstract void Iterate();

    public virtual bool HasPosition()
        => false;

    public virtual bool HasTransform()
        => false;

    public virtual bool HasVelocity()
        => false;

    public virtual bool HasRadius()
        => false;

    public virtual Line GetTransform()
        => new Line();

    public virtual Vector GetVelocity()
        => new Vector();

    public virtual Point GetPosition()
        => new Point();

    public virtual double GetRadius()
        => 0;
}