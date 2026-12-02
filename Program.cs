System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

Shape[] shapes = { new Rect(3, 4), new Circle(1), new Rect(2, 2) };

foreach (Shape s in shapes)
    s.Print();

foreach (Shape s in shapes)
    if (s is IResizable r)
        r.Scale(2);

Console.WriteLine("After scaling:");
foreach (Shape s in shapes)
    s.Print();

Array.Sort(shapes);

Console.WriteLine("Sorted by area:");
foreach (Shape s in shapes)
    s.Print();

public abstract class Shape : IComparable<Shape>
{
    public string Name;

    public Shape(string shapeName)
    {
        Name = shapeName;
    }

    public abstract double Area();

    public void Print()
    {
        Console.WriteLine($"{Name}: {Area():F2}");
    }

    public int CompareTo(Shape other)
    {
        return other.Area().CompareTo(Area());
    }
}

public class Rect : Shape, IResizable
{
    public double W, H;

    public Rect(double width, double height) : base("Rect")
    {
        W = width;
        H = height;
    }

    public override double Area() => W * H;

    public void Scale(double factor)
    {
        W *= factor;
        H *= factor;
    }
}

public class Circle : Shape
{
    public double R;

    public Circle(double radius) : base("Circle")
    {
        R = radius;
    }

    public override double Area() => Math.PI * R * R;
}

public interface IResizable
{
    void Scale(double factor);
}