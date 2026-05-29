using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace ConsoleApp1
{
    public class Animal
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public Animal(string Name, int Age)
        {
            this.Name = Name;
            this.Age = Age;
        }
        public virtual void Sound()
        {
            Console.WriteLine("Animal makes a sound");
        }
        public virtual void INfo()                                                           // Virtual method to be overridden by derived classes
                                                                         
        {
            Console.WriteLine($"Name: {Name}, Age: {Age}");
        }
    }
    public class Dog : Animal
    {
        public string Breed { get; set; } 
        // Additional property specific to the Dog class
        public Dog(string Name, int Age, string Breed) : base(Name, Age)
        {
            this.Breed = Breed;
        }
        public override void Sound()                                                 // Override the Sound method to provide specific behavior for dogs
        {
            Console.WriteLine("Woof!");
        }
        public override void INfo()                                                         
        {
            Console.WriteLine($"Name: {Name}, Age: {Age}, Breed: {Breed}");
        }
    }
    public class Cat : Animal
    {
        public string Color { get; set; }
        public Cat(string Name, int Age, string Color) : base(Name, Age)
        {
            this.Color = Color;
        }
        public override void Sound()
        {
            Console.WriteLine("Meow!");
        }
        public override void INfo()                                                         
        {
            Console.WriteLine($"Name: {Name}, Age: {Age}, Color: {Color}");
        }
    }

}
    

