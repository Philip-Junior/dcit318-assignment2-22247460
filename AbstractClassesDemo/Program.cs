// Abstract Classes and Methods
// Demonstrates an abstract class Shape with an abstract method GetArea(),
// implemented by the derived classes Circle and Rectangle.

Console.WriteLine("=== Abstract Classes and Methods ===");

Shape circle = new Circle(5);
Shape rectangle = new Rectangle(4, 6);

Console.WriteLine($"Circle area (radius 5): {circle.GetArea():F2}");
Console.WriteLine($"Rectangle area (4 x 6): {rectangle.GetArea():F2}");

// Abstract base class. Cannot be instantiated directly; forces derived
// classes to provide their own implementation of GetArea().
abstract class Shape
{
    public abstract double GetArea();
}

// Circle calculates its area using pi * r^2.
class Circle : Shape
{
    private readonly double _radius;

    public Circle(double radius)
    {
        _radius = radius;
    }

    public override double GetArea()
    {
        return Math.PI * _radius * _radius;
    }
}

// Rectangle calculates its area using width * height.
class Rectangle : Shape
{
    private readonly double _width;
    private readonly double _height;

    public Rectangle(double width, double height)
    {
        _width = width;
        _height = height;
    }

    public override double GetArea()
    {
        return _width * _height;
    }
}
