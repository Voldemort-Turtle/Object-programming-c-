using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace Z1
{
    public abstract class Ticket:IComparable<Ticket>
    {
        public string matchName;
        public int ticketNumber;

        protected Ticket(int ticketNumber, string matchName)
        {
            this.matchName = matchName;
            this.ticketNumber = ticketNumber;
        }

        public int CompareTo(Ticket other)
        {
            if(other == null) return 1;
            return ticketNumber.CompareTo(other.ticketNumber);
        }

        public override bool Equals(object obj)
        {
            if (obj == null || !(obj is Ticket))
                return false;

            Ticket other = (Ticket)obj;
            return ticketNumber == other.ticketNumber;
        }

        public override int GetHashCode()
        {
            return ticketNumber.GetHashCode();
        }

        public abstract int GetPrice();
        
           
        
        public override string ToString()
        {
            return "Bilet numer " + ticketNumber + " " + "na mecz " + matchName;
        }

        public class TicketMatchNameComparer : IComparer<Ticket>
        {
            public int Compare([AllowNull] Ticket x, [AllowNull] Ticket y)
            {
                // Handle null cases
                if (x == null && y == null) return 0;
                if (x == null) return 0;
                if (y == null) return 0;

                // Compare match names using ordinal comparison
                return string.Compare(x.matchName, y.matchName);
            }
        }


    }




    /*
     
        [Test]
        public void Ticket_Equals_SameTicketNumber_ReturnsTrue()
        {
            // Arrange
            var ticket1 = new NormalTicket(1, "Match 1");
            var ticket2 = new NormalTicket(1, "Match 2");

            // Act
            bool result = ticket1.Equals(ticket2);

            // Assert
            Assert.IsTrue(result);
        }

        [Test]
        public void Ticket_Equals_DifferentTicketNumber_ReturnsFalse()
        {
            // Arrange
            var ticket1 = new NormalTicket(1, "Match 1");
            var ticket2 = new NormalTicket(2, "Match 2");

            // Act
            bool result = ticket1.Equals(ticket2);

            // Assert
            Assert.IsFalse(result);
        }

        [Test]
        public void Ticket_Equals_Null_ReturnsFalse()
        {
            // Arrange
            var ticket = new NormalTicket(1, "Match 1");

            // Act
            bool result = ticket.Equals(null);

            // Assert
            Assert.IsFalse(result);
        }

        [Test]
        public void Ticket_GetHashCode_SameTicketNumber_ReturnsSameHashCode()
        {
            // Arrange
            var ticket1 = new NormalTicket(1, "Match 1");
            var ticket2 = new NormalTicket(1, "Match 2");

            // Act
            int hashCode1 = ticket1.GetHashCode();
            int hashCode2 = ticket2.GetHashCode();

            // Assert
            Assert.AreEqual(hashCode1, hashCode2);
        }

        [Test]
        public void Ticket_GetHashCode_DifferentTicketNumber_ReturnsDifferentHashCode()
        {
            // Arrange
            var ticket1 = new NormalTicket(1, "Match 1");
            var ticket2 = new NormalTicket(2, "Match 2");

            // Act
            int hashCode1 = ticket1.GetHashCode();
            int hashCode2 = ticket2.GetHashCode();

            // Assert
            Assert.AreNotEqual(hashCode1, hashCode2);
        }

        [Test]
        public void Ticket_ToString_ReturnsCorrectString()
        {
            // Arrange
            var ticket = new NormalTicket(1, "Match 1");

            // Act
            string result = ticket.ToString();

            // Assert
            Assert.AreEqual("Bilet numer 1 na mecz Match 1", result);
        }*/
}
