using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public interface IPrintable
    {
        void Print();
    }

    public interface IBookable
    {
        bool Book();
        bool Cancel();
        bool IsBooked { get; }
    }
    ///
   

public abstract class Ticket : IPrintable, IBookable, ICloneable
    {
        private static int counter = 0;
        private bool booked = false;

        public int TicketID { get; private set; }
        public string MovieName { get; set; }
        public decimal Price { get; set; }

        public Ticket()
        {
            TicketID = ++counter;
        }

        public bool IsBooked => booked;

        public bool Book()
        {
            if (booked) return false;
            booked = true;
            return true;
        }

        public bool Cancel()
        {
            if (!booked) return false;
            booked = false;
            return true;
        }

        public decimal AfterTax => Price + Price * 0.14m; // 14% tax

        public abstract void Print();
        public abstract object Clone();
    }
    //////
    public class StandardTicket : Ticket
    {
        public string Seat { get; set; } = "A5";

        public override void Print()
        {
            Console.WriteLine($"[Ticket #{TicketID}] {MovieName} | Standard | Seat: {Seat} | Price: {Price} | After Tax: {AfterTax} | Booked: {(IsBooked ? "Yes" : "No")}");
        }

        public override object Clone()
        {
            return new StandardTicket
            {
                MovieName = this.MovieName,
                Price = this.Price,
                Seat = this.Seat
            };
        }
    }
    /////////
    public class VIPTicket : Ticket
    {
        public string Lounge { get; set; } = "Yes";
        public decimal Fee { get; set; } = 50;

        public override void Print()
        {
            Console.WriteLine($"[Ticket #{TicketID}] {MovieName} | VIP | Lounge: {Lounge} | Fee: {Fee} | Price: {Price} | After Tax: {AfterTax} | Booked: {(IsBooked ? "Yes" : "No")}");
        }

        public override object Clone()
        {
            return new VIPTicket
            {
                MovieName = this.MovieName,
                Price = this.Price,
                Fee = this.Fee,
                Lounge = this.Lounge
                // Booked = false automatically
            };
        }
    }
    /////////////
    public class IMAXTicket : Ticket
    {
        public string Screen3D { get; set; } = "Yes";

        public override void Print()
        {
            Console.WriteLine($"[Ticket #{TicketID}] {MovieName} | IMAX | 3D: {Screen3D} | Price: {Price} | After Tax: {AfterTax} | Booked: {(IsBooked ? "Yes" : "No")}");
        }

        public override object Clone()
        {
            return new IMAXTicket
            {
                MovieName = this.MovieName,
                Price = this.Price,
                Screen3D = this.Screen3D
            };
        }
    }
    ////////
    

public class Cinema
    {
        private List<IPrintable> tickets = new List<IPrintable>();
        public bool IsOpen { get; private set; } = false;

        public void Open()
        {
            IsOpen = true;
            Console.WriteLine("=== Cinema Opened ===\n");
        }

        public void Close()
        {
            IsOpen = false;
            Console.WriteLine("=== Cinema Closed ===");
        }

        public void AddTicket(Ticket t) => tickets.Add(t);

        public void PrintAllTickets()
        {
            Console.WriteLine("--- All Tickets ---");
            foreach (var t in tickets)
                t.Print();
            Console.WriteLine();
        }
    }
    /////////
   public static class BookingHelper
{
    public static void PrintAll(IPrintable[] printables)
    {
        Console.WriteLine("--- BookingHelper.PrintAll ---");
        foreach (var p in printables)
            p.Print();
        Console.WriteLine();
    }
}
}
