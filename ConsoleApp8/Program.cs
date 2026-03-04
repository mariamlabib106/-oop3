namespace ConsoleApp8
{
    #region Ticket Base Class
    public class Ticket
    {
        private static int totalTickets = 0;
        private static int lastId = 0;

        public string MovieName { get; set; }

        private decimal price;
        public decimal Price
        {
            get { return price; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Price must be greater than 0");
                price = value;
            }
        }

        public int TicketId { get; }

        public Ticket(string movieName, decimal price)
        {
            MovieName = movieName;
            Price = price;

            TicketId = ++lastId;
            totalTickets++;
        }

        public decimal PriceAfterTax
        {
            get { return Price * 1.14m; }  
        }

        public static int GetTotalTickets()
        {
            return totalTickets;
        }

        public override string ToString()
        {
            return $"Ticket ID: {TicketId} | Movie: {MovieName} | Price: {Price} | After Tax: {PriceAfterTax}";
        }
    }
    #endregion

    #region Child Classes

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
            return base.ToString() + $" | Seat: {SeatNumber} | Type: Standard";
        }
    }

    public class VIPTicket : Ticket
    {
        public bool LoungeAccess { get; set; }
        public decimal ServiceFee { get; } = 50;

        public VIPTicket(string movieName, decimal price, bool loungeAccess)
            : base(movieName, price + 50)  
        {
            LoungeAccess = loungeAccess;
        }

        public override string ToString()
        {
            return base.ToString() + $" | Lounge Access: {LoungeAccess} | Type: VIP";
        }
    }

    public class IMAXTicket : Ticket
    {
        public bool Is3D { get; set; }

        public IMAXTicket(string movieName, decimal price, bool is3D)
            : base(movieName, is3D ? price + 30 : price)
        {
            Is3D = is3D;
        }

        public override string ToString()
        {
            return base.ToString() + $" | 3D: {Is3D} | Type: IMAX";
        }
    }

    #endregion

    #region Composition - Projector Class
    public sealed class Projector
    {
        public void Start()
        {
            Console.WriteLine("Projector is ON ");
        }

        public void Stop()
        {
            Console.WriteLine("Projector is OFF ");
        }
    }
    #endregion

    #region Cinema Class
    public class Cinema
    {
        public string CinemaName { get; set; }

        private Projector projector;  
        private Ticket[] tickets = new Ticket[20];

        public Cinema(string name)
        {
            CinemaName = name;
            projector = new Projector();  
        }

        public void AddTicket(Ticket t)
        {
            for (int i = 0; i < tickets.Length; i++)
            {
                if (tickets[i] == null)
                {
                    tickets[i] = t;
                    Console.WriteLine("Ticket Added Successfully");
                    return;
                }
            }

            Console.WriteLine("Cinema is Full!");
        }

        public void PrintAllTickets()
        {
            Console.WriteLine($"\nTickets in {CinemaName}:");
            foreach (var ticket in tickets)
            {
                if (ticket != null)
                    Console.WriteLine(ticket);
            }
        }

        public void OpenCinema()
        {
            Console.WriteLine($"{CinemaName} is Opening...");
            projector.Start();
        }

        public void CloseCinema()
        {
            Console.WriteLine($"{CinemaName} is Closing...");
            projector.Stop();
        }
    }
    #endregion
 
    internal class Program
    {
        static void Main(string[] args)
        {
            #region q1
            /*
             * a)Composition
             * b)Association
             * c)Inheritance
             * d)Aggregation
             * e)Dependency
             */
            #endregion
            #region q2
            /*
             * a)
             * تقدر
             * طالما فيه inheritance، فالـ protected member متاح للـ child class حتى لو في Assembly تانية
             * لا مينفعش أوصله من بره عن طريق object instance
            لأن protected بيتشاف بس جوه الكلاس نفسه أو الكلاسات الوراثة منه
 
             * 
             * 
             * 
             * 
             * 
             * 
             * 
             * b)protected internal:
             * الميمبر متاح لو
             * جوه نفس الـ Assembly (حتى من غير inheritance)
                     او
            في أي Child class حتى لو في Assemblyمختلفة
             
            private protected:
            الميمبر متاح لو
            جوه نفس الـ Assembly
            و
            عن طريق inheritance فقط


             * c)لما تتحط على Class:
             *              * تمنع الوراثه 
             * لما تتحط على method :
             * method تفضل override مرة واحدة
             * 
             * 
             * 
             * 
             * 
             * 
             * 
             * 
             * d)ينفع 
             * sealed تمنع الوراثة فقط
             * مش تمنع إنشاء object 
             */
            #endregion
            #region p2
            Cinema cinema = new Cinema("Galaxy Cinema");

            cinema.OpenCinema();

            Ticket standard = new StandardTicket("Avengers", 100, "A5");
            Ticket vip = new VIPTicket("Batman", 200, true);
            Ticket imax = new IMAXTicket("Avatar", 150, true);

            cinema.AddTicket(standard);
            cinema.AddTicket(vip);
            cinema.AddTicket(imax);

            cinema.PrintAllTickets();

            Console.WriteLine($"\nTotal Tickets Created: {Ticket.GetTotalTickets()}");

            cinema.CloseCinema();

            #endregion
        }
    }
}
