using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace projekt
{
    public class AnimalCollection<T> : IEnumerable<T>
    {
        public List<T> animals = new List<T>();


        public int Count => animals.Count;
        public void Add(T animal)
        {
            animals.Add(animal);
        }
        

        public IEnumerator<T> GetEnumerator()
        {
            return animals.GetEnumerator();
        }

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
