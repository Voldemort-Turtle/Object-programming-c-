using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Text;

namespace Lab
{
    public abstract class Ticket//:IComparable<Ticket>
    {
        public string matchName;
        public int ticketNumber;
        [JsonProperty("ticket_no")]
        public string lol = "soe,a";
        
        public Ticket()
        {
             string json = JsonConvert.SerializeObject(lol);
            Console.WriteLine(json);
            File.WriteAllText("plik.json",json);
        }
        
       
        protected Ticket(int ticketNumber ,string matchName)
        {
            this.matchName = matchName;
            this.ticketNumber = ticketNumber;
        }

        

        public override bool Equals(object obj)
        {
            
            return obj is Ticket ticket &&

                   ticketNumber == ticket.ticketNumber;
                  
        }

        public override int GetHashCode()
        {
            return HashCode.Combine( ticketNumber);
        }

        public abstract int GetPrice();

        public override string ToString()
        {
            return "Bilet numer "+ticketNumber+" na mecz "+matchName;
        }

        public class TicketMatchNameComparer : IComparer<Ticket>
        {
            public int Compare(Ticket x, Ticket y)
            {
                if (x == null || y == null)
                {
                    return 0;
                }

                return string.Compare(x.matchName, y.matchName);
            }
            
        }



    }
}
