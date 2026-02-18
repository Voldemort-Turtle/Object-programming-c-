using System;
using System.Collections.Generic;
using System.Text;

namespace projekt
{
    public class Cat:Animal
    {
        public Cat(string name) : base(name)
        {
        }
        public new void MakeSound()
        {
            Console.WriteLine("Meow!");
        }
    }
}
