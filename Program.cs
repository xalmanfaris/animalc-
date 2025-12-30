using System;

class Animal
{
    public string Name { get; set; }
    public int Age { get; set; }

    public void Speak()
    {
        Console.WriteLine($"Name: {Name}, Age: {Age}");
    }
}

class Dog : Animal
{
    public string Breed { get; set; }
}

class Cat : Animal
{
    public void Meow()
    {
        Console.WriteLine("Meow!");
    }
}

class Program
{
    static void Main()
    {
        Dog dog = new Dog
        {
            Name = "Buddy",
            Age = 3,
            Breed = "Golden Retriever"
        };

        Cat cat = new Cat
        {
            Name = "Whiskers",
            Age = 2
        };

        dog.Speak();
        cat.Speak();
        cat.Meow();
    }
}
