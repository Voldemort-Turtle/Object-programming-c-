using System;
using System.Text.Json;
namespace Z1
{
    public class Osoba
    {
        public string Imie { get; set; }
        public int Wiek { get; set; }
    }
    
    public class Program
    {
        public static void serializer()
        {
            Osoba osoba = new Osoba { Imie = "Jan", Wiek = 30 };
            string json = System.Text.Json.JsonSerializer.Serialize(osoba);
            Console.WriteLine("Zserializowany JSON:");
            Console.WriteLine(json);
        }

        public static void Main(string[] args)
        {
            Console.WriteLine("siema");
            serializer();
        }
        
    }
}
