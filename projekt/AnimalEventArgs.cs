using System;
using System.Collections.Generic;
using System.Text;

namespace projekt
{
    public class AnimalEventArgs : EventArgs
    {
        public Animal Animal  { get  ; }

        public AnimalEventArgs(Animal animal)
        {
            if(animal == null) throw new ArgumentNullException(nameof(animal));
            Animal = animal;
        }
    }
}
