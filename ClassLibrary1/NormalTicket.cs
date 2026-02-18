using System;
using System.Collections.Generic;
using System.Text;

namespace Z1
{
    public sealed class NormalTicket:Ticket
    {
        
            public NormalTicket(int ticketNumber, string matchName)
                : base(ticketNumber, matchName) { }

            public override int GetPrice() => 50;
        
    }
}
