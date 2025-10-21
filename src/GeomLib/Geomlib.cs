using System.Diagnostics;

namespace GeomLib;

public struct Point
{
    public double x { get; set; }
    public double y { get; set; }

    public Point(double X, double Y)
    {
        x = X;
        y = Y;
    }

    public Point(Point point)
    {
        x = point.x;
        y = point.y;
    }

    public static Point operator +(Point point1, Point point2)
        => new Point(point1.x + point2.x, point1.y + point2.y);

    public static Point operator +(Point point, Vector vector)
        => new Point(point.x + vector.x, point.y + vector.y);

    public static double DistanceToPoint(Point a, Point b)
        => Math.Sqrt((a.x - b.x) * (a.x - b.x) + (a.y - b.y) * (a.y - b.y));
    public double DistanceToLine(Line line)
    {
        Vector begin_to_point = new Vector(line.begin, this);
        double sc1 = Vector.DotProduct(begin_to_point, line.ToVector());
        double sc2 = Vector.DotProduct(line.ToVector(), line.ToVector());
        double t = sc1 / sc2;

        if (t < 0)
            return DistanceToPoint(this, line.begin);
        else if (t < 1)
        {
            Vector result = new Vector(this, line.begin + line.ToVector() * t);
            return result.Length();
        }
        else
            return DistanceToPoint(this, line.end);
    }
}

public struct Line
{
    public Point begin { get; set; }
    public Point end { get; set; }

    public Line(Point Begin, Point End)
    {
        begin = Begin;
        end = End;
    }

    public Vector ToVector()
        => new Vector(end.x - begin.x, end.y - begin.y);

    public double Length()
        => Point.DistanceToPoint(begin, end);

    public double DistanceToPoint(Point point)
        => point.DistanceToLine(this);

    public static Point? FindIntersection(Line line1, Line line2)
    {
        double a, b;
        Vector displace;
        Vector AB = line1.ToVector();
        Vector CD = line2.ToVector();

        // Degenerate (zero-length) segments: no intersection for our use-case
        if (AB.Length() == 0 || CD.Length() == 0)
            return null;

        Vector AC = new Vector(line1.begin, line2.begin);
        Vector AD = new Vector(line1.begin, line2.end);
        Vector CA = new Vector(line2.begin, line1.begin);
        Vector CB = new Vector(line2.begin, line1.end);

        double ABAC = AB.VectorProductKComponent(AC);
        double ABAD = AB.VectorProductKComponent(AD);
        double CDCA = CD.VectorProductKComponent(CA);
        double CDCB = CD.VectorProductKComponent(CB);

        if (ABAC * ABAD > 0 || CDCA * CDCB > 0)
            return null;
        if (ABAC * ABAD < 0 && CDCA * CDCB < 0)
        {
            a = line1.begin.DistanceToLine(line2);
            b = line1.end.DistanceToLine(line2);
            Console.WriteLine($"{a} {b}");
            displace = line1.ToVector() * (a / (a + b));
            return line1.begin + displace;
        }
        if (ABAC == 0)
            return new Point(line2.begin);
        if (ABAD == 0)
            return new Point(line2.end);
        if (CDCA == 0)
            return new Point(line1.begin);
        if (CDCB == 0)
            return new Point(line1.end);
        return null;
    }
}

public struct Vector
{
    public double x { get; set; }
    public double y { get; set; }

    public Vector(double X, double Y)
    {
        x = X;
        y = Y;
    }

    public Vector(Point begin, Point end)
    {
        x = end.x - begin.x;
        y = end.y - begin.y;
    }

    public static double DotProduct(Vector a, Vector b)
        => a.x * b.x + a.y * b.y;

    public double Length()
        => Math.Sqrt(x * x + y * y);

    public double VectorProductKComponent(Vector vector)
        => this.x * vector.y - this.y * vector.x;

    public Vector RotateCounterCl(double rad)
    {
        double temp_x = x;
        x = x * Math.Cos(rad) - y * Math.Sin(rad);
        y = y * Math.Cos(rad) + temp_x * Math.Sin(rad);
        return this;
    }

    public Line ToLine(Point begin)
        => new Line(begin, begin + this);

    public static Vector operator *(Vector vector, double num)
        => new Vector(vector.x * num, vector.y * num);
    public static Vector operator /(Vector vector, double num)
    => new Vector(vector.x / num, vector.y / num);

    public static Vector operator +(Vector vector1, Vector vector2)
        => new Vector(vector1.x + vector2.x, vector1.y + vector2.y);

    public static Vector operator -(Vector vector)
        => new Vector() { x = -vector.x, y = -vector.y };

    public static Vector operator -(Vector vector1, Vector vector2)
        => new Vector() { x = vector1.x - vector2.x, y = vector1.y - vector2.y};

    public Vector Reflect(Vector vector_mirror)
    {
        Vector projected = vector_mirror
            * DotProduct(this, vector_mirror)
            / (vector_mirror.Length() * vector_mirror.Length())
            - this;
        return this + projected * 2;
    }

    public double FindSin(Vector vector)
    {
        double lenA = this.Length();
        double lenB = vector.Length();
        if (lenA == 0 || lenB == 0)
            return 0;
        return Math.Abs(VectorProductKComponent(vector)) / (lenA * lenB);
    }
}
