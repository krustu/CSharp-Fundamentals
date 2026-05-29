using ConsoleApp1;
using System;

public class Program
{
    public static void Main()
    {
        Animal animal = new Animal("Generic Animal", 0);
        Dog dog = new Dog("Buddy", 3, "Golden Retriever");
        Cat cat = new Cat("Whiskers", 2, "Black");
        animal.INfo();
        animal.Sound();

        dog.INfo();
        dog.Sound();

        cat.INfo();
        cat.Sound();
        Console.ReadKey();
        Animal Dog = new Dog("Nicky", 31, "Golden Retriever");
        dog.INfo();
        Dog.Sound();



    }
}
