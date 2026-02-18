using System;
using System.Collections.Generic;
using System.Text;

namespace projekt
{
    public abstract class Animal : IAnimal,IComparable<Animal>
    {

        private string name;
        public string Name
        { 
            get { return name; }
            set { name = value; }
        }

        protected Animal(string name)
        {
            this.name = name;
           
        } 

        public int CompareTo(Animal other)
        {
            if (other == null)
                return 1;

            //string name1 = this.Name.ToLower();
           // string name2 = other.Name.ToLower();

            if (this == other)
                return 0;
            else if (this.CompareTo(other) < 0)
                return -1;
            else
                return 1;
        }

        public override bool Equals(object obj)
        {
            Animal other = (Animal)obj;
            return obj is Animal &&
                   this.name == other.name;

            
        }

        public override int GetHashCode()
        {
            return name.GetHashCode();
        }

        public new void MakeSound()
        {
            
        }
       
      

    }



}
