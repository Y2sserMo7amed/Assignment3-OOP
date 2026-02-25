using System;

namespace Assignment3_OOP
{
    public sealed class Projector
    {
        public bool IsRunning { get; private set; }

        public void Start()
        {
            IsRunning = true;
            Console.WriteLine("Projector started.");
        }

        public void Stop()
        {
            IsRunning = false;
            Console.WriteLine("Projector stopped.");
        }
    }

    public class Ticket
    {
        private static int _counter = 0;

        public int TicketId { get; }
        public string MovieName { get; set; }

        private decimal _price;
        public decimal Price
        {
            get => _price;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Price must be > 0");
                _price = value;
            }
        }

        public decimal PriceAfterTax => Price * 1.14m;

        public Ticket(string movieName, decimal price)
        {
            TicketId = ++_counter;
            MovieName = movieName;
            Price = price;
        }

        public static int GetTotalTickets() => _counter;

        public override string ToString()
        {
            return $"Ticket #{TicketId} | {MovieName} | Price: {Price:0.##} EGP | After Tax: {PriceAfterTax:0.00} EGP";
        }
    }

    public class StandardTicket : Ticket
    {
        public string SeatNumber { get; set; }

        public StandardTicket(string movieName, decimal price, string seatNumber)
            : base(movieName, price)
        {
            SeatNumber = seatNumber;
        }

        public override string ToString()
        {
            return base.ToString() + $" | Seat: {SeatNumber}";
        }
    }

    public class VIPTicket : Ticket
    {
        public bool LoungeAccess { get; set; }
        public decimal ServiceFee { get; } = 50m;

        public VIPTicket(string movieName, decimal price, bool loungeAccess)
            : base(movieName, price)
        {
            LoungeAccess = loungeAccess;
        }

        public override string ToString()
        {
            string lounge = LoungeAccess ? "Yes" : "No";
            return base.ToString() + $" | Lounge: {lounge} | Service Fee: {ServiceFee:0.##} EGP";
        }
    }

    public class IMAXTicket : Ticket
    {
        public bool Is3D { get; set; }

        public IMAXTicket(string movieName, decimal price, bool is3D)
            : base(movieName, price)
        {
            Is3D = is3D;

            if (Is3D)
                Price += 30m;
        }

        public override string ToString()
        {
            string is3dText = Is3D ? "Yes" : "No";
            return base.ToString() + $" | IMAX 3D: {is3dText}";
        }
    }

    public sealed class Booking
    {
        private static int _bookingCounter = 0;
        public string RefCode { get; }

        public Booking()
        {
            RefCode = "BK-" + (++_bookingCounter);
        }
    }

    public class Cinema
    {
        public string CinemaName { get; set; }

        private Projector _projector = new Projector();
        private Ticket[] _tickets = new Ticket[20];

        public Cinema(string cinemaName)
        {
            CinemaName = cinemaName;
        }

        public void OpenCinema()
        {
            Console.WriteLine("** Cinema Opened **");
            _projector.Start();
            Console.WriteLine();
        }

        public void CloseCinema()
        {
            Console.WriteLine();
            Console.WriteLine("** Cinema Closed **");
            _projector.Stop();
        }

        public bool AddTicket(Ticket t)
        {
            for (int i = 0; i < _tickets.Length; i++)
            {
                if (_tickets[i] == null)
                {
                    _tickets[i] = t;
                    return true;
                }
            }
            return false;
        }

        public void PrintAllTickets()
        {
            Console.WriteLine("** All Tickets **");

            foreach (var t in _tickets)
            {
                if (t != null)
                    Console.WriteLine(t);
            }

            Console.WriteLine();
            Console.WriteLine("** Statistics **");
            Console.WriteLine($"Total Tickets Created: {Ticket.GetTotalTickets()}");
        }
    }

    class Program
    {
        static decimal GroupDiscount(int count, decimal priceEach, decimal discountPercent)
        {
            decimal total = count * priceEach;
            decimal discountAmount = total * (discountPercent / 100m);
            return total - discountAmount;
        }

        static void Main(string[] args)
        {

            Cinema cinema = new Cinema("Grand Cinema");
            cinema.OpenCinema();

            Ticket t1 = new StandardTicket("Inception", 120m, "A-5");
            Ticket t2 = new VIPTicket("Avengers", 200m, true);
            Ticket t3 = new IMAXTicket("Dune", 180m, false);

            cinema.AddTicket(t1);
            cinema.AddTicket(t2);
            cinema.AddTicket(t3);

            cinema.PrintAllTickets();

            Booking b1 = new Booking();
            Booking b2 = new Booking();
            Console.WriteLine();
            Console.WriteLine($"Booking Ref 1: {b1.RefCode}");
            Console.WriteLine($"Booking Ref 2: {b2.RefCode}");

            decimal discounted = GroupDiscount(5, 100m, 10m);
            Console.WriteLine();
            Console.WriteLine($"Group Discount (5 x 100 EGP): {discounted:0.##} EGP (10% off)");

            cinema.CloseCinema();
        }
    }
}