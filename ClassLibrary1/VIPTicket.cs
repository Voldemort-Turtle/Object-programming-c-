using System;
using System.Collections.Generic;
using System.Text;

namespace Z1
{
    public sealed class VIPTicket : Ticket
    {
        public override int GetPrice()
        {
            return 150;
        }
    
        public VIPTicket(int ticketNumber,string matchName):base(ticketNumber,matchName)
        {
            
        }


    }
}

/*[Test]
        public void VIPTicket_GetPrice_ReturnsCorrectPrice()
        {
            // Arrange
            var ticket = new VIPTicket(1, "VIP Match");

            // Act
            double price = ticket.GetPrice();

            // Assert
            Assert.AreEqual(150.00, price);
        }

        [Test]
        public void VIPTicket_IsSealed()
        {
            // Arrange
            Type vipTicketType = typeof(VIPTicket);

            // Act

            // Assert
            Assert.IsTrue(vipTicketType.IsSealed);
        }*/