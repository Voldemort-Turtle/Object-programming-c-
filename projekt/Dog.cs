using System;
using System.Collections.Generic;
using System.Text;

namespace projekt
{
    public class Dog : Animal, IMovable
    {
        public Dog(string name) : base(name)
        {
        }

        public void Move()
        {
            Console.WriteLine("Dog is running!");
        }
        public new void MakeSound()
        {
            Console.WriteLine("Woof!");
        }

    }
}
