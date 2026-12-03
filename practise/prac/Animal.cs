using System;
using System.Collections.Generic;
using System.Text;

namespace prac
{
    class Animal
    {
        public virtual void Sound()
        {
            Console.WriteLine("Animal makes a sound");
        }
    }

    class Dog : Animal
    {
        public override void Sound()
        {
            Console.WriteLine("Dog barks");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Animal animal = new Animal();
            animal.Sound();

            Dog dog = new Dog();
            dog.Sound();

            Animal animal2 = new Dog();
            animal2.Sound();

        }
    }
}
