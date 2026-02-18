namespace Z1
{
    internal interface ITicketSeller
    {
        public string SellTicket(Ticket ticket, TicketSoldHandler handler);
    }
}