abstract class Animal
{
    public string Name;


    //Constructor
    public Animal(string name)
    {
        Name= name;
    }
    public void Eat()
    {
        Console.WriteLine($"{Name} is eating.");
    }

    public abstract void MakeSound();
}

class Dog : Animal
{
    public Dog(string name) : base(name) // base constructor to initialize the Name property
    {
    }
    public sealed override void MakeSound() // Sealed method cannot be overridden by derived classes
    {
        Console.WriteLine($"{Name} says: Dog!");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Dog dog = new Dog("Tommy");
        dog.Eat(); // Output: Tommy is eating.
        dog.MakeSound(); // Output: Tommy says: Dog!


        Console.WriteLine("Runtime Type: " + dog.GetType().Name);
        Console.WriteLine("Compile-time Type: " + typeof(Dog).Name);
    }
}