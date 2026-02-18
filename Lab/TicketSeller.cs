using Newtonsoft.Json;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Lab
{
    public sealed class TicketSeller
    {
        public event TicketSoldHandler TicketSold;
        private int ticketSold;
        private List<Ticket> soldTickets = new List<Ticket>();



        public string SellTicket(Ticket ticket, TicketSoldHandler handler)
        {
            // Sprawdź, czy ten bilet już został sprzedany
       

            if (soldTickets.Contains(ticket))
            {
                return "Bilet ten już został sprzedany!";
            }

            // Dodaj bilet do listy sprzedanych
            soldTickets.Add(ticket);

            // Wywołaj handler (jeśli jest)
           
         
                TicketSold += handler;
                TicketSold?.Invoke(ticket);

            

            return "Bilet numer " + ticket.ticketNumber + " na mecz " + ticket.matchName + " został sprzedany.";
        }

        public string GetTicketsSoldOrdered(IComparer<Ticket> comparer)
        {
            List<Ticket> orderedTickets = new List<Ticket>(soldTickets);
            orderedTickets.Sort(delegate (Ticket a, Ticket b)
            {
                return a.matchName.CompareTo(b.matchName);
            });

            StringBuilder sb = new StringBuilder();

            foreach (Ticket ticket in orderedTickets)
            {

                sb.AppendLine(ticket.ToString() + " - cena: " + ticket.GetPrice() + " zł");
                //sb.AppendLine();
            }

            return sb.ToString();
        }
        public string GetTicketsSoldOrdered()
        {
            List<Ticket> orderedTickets = new List<Ticket>(soldTickets);
            //orderedTickets.Sort((a, b) => a.ticketNumber.CompareTo(b.ticketNumber));
            int Compar(Ticket a,Ticket b)
            {
                return (a.ticketNumber.CompareTo(b.ticketNumber));
                //return int.Compare(a.ticketNumber,b.ticketNumber);
            }
            orderedTickets.Sort();
            StringBuilder sb = new StringBuilder();

            foreach (Ticket ticket in orderedTickets)
            {
                sb.AppendLine(ticket.ToString()+ " - cena: " + ticket.GetPrice() + " zł");
            }

            return sb.ToString();
        }

       

        public string GetTicketsSold()
        {
            StringBuilder sb = new StringBuilder();

            foreach (Ticket ticket in soldTickets)
            {
                sb.AppendLine("Bilet numer "+ticket.ticketNumber.ToString()+" na mecz " + ticket.matchName+" - cena: "+ticket.GetPrice()+" zł");
            }

            return sb.ToString();
        }

       
    }
}
