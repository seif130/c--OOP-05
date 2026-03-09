using c__OOP_05;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace c__OOP_03
{
    public class Ticket : ICloneable, IPrintTable, IBookTable
    {
        private static int _ticketCounter = 0;
        public int Ticketid { get; }
        public string MovieName { get; set; }
        public decimal Price { get; set; }

        public bool IsBooked { get; private set; }
        public Ticket(string movieName, decimal price)
        {
            Ticketid = ++_ticketCounter;
            MovieName = movieName;
            Price = price > 0 ? price : 0;
            IsBooked = false;
        }

        public void Book()
        {
            if (IsBooked)
            {
                Console.WriteLine($"ticket for {MovieName} is alerdady book");

            }
            else {
                IsBooked = true;
            }

        }

        public void Cancel()
        {
            if (IsBooked)
            {
                Console.WriteLine($"cant cancel ticket for {MovieName} is not book");

            }
            else {
                IsBooked = false;
            }

        }

        public virtual decimal Priceaftertax()
        {
            return Price * 1.14m;
        }
        public static int GetTotalTickets()
        {
            return _ticketCounter;
        }

        public virtual string PrintTicket()
        {
            return $"Ticket ID: {Ticketid}, Movie: {MovieName}, Price: {Price:C}, status : {(IsBooked ? "booked" : "avalible")},   Price after tax: {Priceaftertax():C} ";
        }

        public void SetPrice(decimal price)
        {
            Price = price > 0 ? price : 0;
        }

        public void SetPrice(decimal baseprice, decimal multiplier)
        {
            Price = baseprice * multiplier > 0 ? baseprice * multiplier : 0;

        }

        public Ticket deepcopy()
        {

            return new Ticket(this.MovieName, this.Price);

        }

        public object Clone()
        {
          return new Ticket(this.MovieName, this.Price)
          {
              IsBooked = this.IsBooked
          };    
        }
    }


}
