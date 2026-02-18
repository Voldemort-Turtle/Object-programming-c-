using System;
using System.Collections.Generic;
using System.Text;

namespace Lab
{
    public sealed class NormalTicket : Ticket
    {
        public NormalTicket(int ticketNumber, string matchName) :base(ticketNumber, matchName) 
        {
        }

        public override int GetPrice()
        {
            return 50;
        }

    }
}
