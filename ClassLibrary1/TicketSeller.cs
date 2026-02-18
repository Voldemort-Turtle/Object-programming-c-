using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
namespace Z1
{
    public delegate void TicketSoldHandler(Ticket ticket);

    public sealed class TicketSeller : ITicketGetter, ITicketSeller
    {
        private  List<Ticket> ticketsSold = new List<Ticket>();

        public TicketSeller() { }

        public TicketSeller(List<Ticket> ticketsSold)
        {
            //List<Ticket> ticketsSold = new List<Ticket>();
            this.ticketsSold = ticketsSold;
        }

        public string SellTicket(Ticket ticket, TicketSoldHandler handler)
        {
            if (ticketsSold.Contains(ticket))
            {
                return "Bilet ten już został sprzedany!";
            }

            ticketsSold.Add(ticket);
            handler?.Invoke(ticket);

            return $"Bilet numer {ticket.ticketNumber} na mecz {ticket.matchName} został sprzedany.";
        }

        public string GetTicketsSold()
        {
            var result = new StringBuilder();

            foreach (var ticket in ticketsSold)
            {
                result.AppendLine($"Bilet numer {ticket.ticketNumber} na mecz {ticket.matchName} - cena: {ticket.GetPrice()} zł");
            }
           
            return result.ToString();
        }
       

        public string GetTicketsSoldOrdered()
        {
            // 1. Sortuj bilety po numerze
            var posortowaneBilety = new List<Ticket>(ticketsSold);
            posortowaneBilety.Sort();

            // 2. Buduj wynik
            var wynik = new StringBuilder();

            foreach (var bilet in posortowaneBilety)
            {
                wynik.AppendLine($"Bilet numer {bilet.ticketNumber} na mecz {bilet.matchName} - cena: {bilet.GetPrice()} zł");
            }

            return wynik.ToString();
        }

        public string GetTicketsSoldOrdered(IComparer<Ticket> comparer)
        {
            // 1. Tworzymy posortowaną listę biletów
            List<Ticket> posortowaneBilety = new List<Ticket>(ticketsSold);
            posortowaneBilety.Sort(comparer);

            // 2. Przygotowujemy zmienną na wynik
            string wynik = "";

            // 3. Dla każdego biletu w posortowanej liście
            foreach (Ticket bilet in posortowaneBilety)
            {
                // 4. Dodajemy informacje o bilecie do wyniku
                string linia = $"Bilet numer {bilet.ticketNumber} na mecz {bilet.matchName} - cena: {bilet.GetPrice()} zł";
                wynik += linia;
            }

            // 5. Zwracamy wynik (usuwamy ostatnią zbędną nową linię)
            return wynik.TrimEnd();
        }
    }
}
