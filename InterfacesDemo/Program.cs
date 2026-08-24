// Interfaces
// Demonstrates an interface IMovable implemented by two unrelated classes,
// Car and Bicycle, each providing its own Move() behavior.

Console.WriteLine("=== Interfaces ===");

IMovable car = new Car();
IMovable bicycle = new Bicycle();

car.Move();
bicycle.Move();

// Interface defining a contract: any implementing class must provide Move().
interface IMovable
{
    void Move();
}

// Car implements IMovable in its own way.
class Car : IMovable
{
    public void Move()
    {
        Console.WriteLine("Car is moving");
    }
}

// Bicycle implements IMovable in its own way.
class Bicycle : IMovable
{
    public void Move()
    {
        Console.WriteLine("Bicycle is moving");
    }
}
