// Inheritance and Method Overriding
// Demonstrates a base class Animal and derived classes Dog and Cat that
// override the MakeSound() method.

Console.WriteLine("=== Inheritance and Method Overriding ===");

Animal genericAnimal = new Animal();
Dog dog = new Dog();
Cat cat = new Cat();

genericAnimal.MakeSound();
dog.MakeSound();
cat.MakeSound();

// Base class representing a generic animal.
class Animal
{
    // Prints a generic sound. Marked virtual so derived classes can override it.
    public virtual void MakeSound()
    {
        Console.WriteLine("Some generic sound");
    }
}

// Dog is a specific type of Animal that barks.
class Dog : Animal
{
    public override void MakeSound()
    {
        Console.WriteLine("Bark");
    }
}

// Cat is a specific type of Animal that meows.
class Cat : Animal
{
    public override void MakeSound()
    {
        Console.WriteLine("Meow");
    }
}
