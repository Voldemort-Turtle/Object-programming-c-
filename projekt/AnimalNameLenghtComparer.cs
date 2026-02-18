using System;
using System.Collections.Generic;

namespace projekt
{
    public class AnimalNameLengthComparer : IComparer<Animal>
    {
        public int Compare(Animal x, Animal y)
        {
            

            return x.Name.Length.CompareTo(y.Name.Length);
        }
    }
}