namespace ClassLibraryOOP01
{


    #region classLibrary
    //public enum TicketType 

    //{
    //    Standard,

    //    VIP,

    //    IMAX



    //}




    // public struct Seat
    // {
    //    public char Row { get; set; }
    //    public int Number { get; set; }

    //    public Seat(char row, int number)
    //    {
    //        Row = row;
    //        Number = number;
    //    }

    //    public override string ToString()
    //    {
    //        return $"{Row}{Number}";
    //    }
    // }



    //public class Ticket
    //{
    //    public string MovieName { get; set; }
    //    public TicketType Type { get; set; }
    //    public Seat Seat { get; set; }
    //    private double Price { get; set; }


    //    public Ticket(string movie, TicketType type, Seat seat, double price) : this(movie) 
    //    {
    //        Type = type;
    //        Seat = seat;
    //        Price = price;
    //    }


    //    public Ticket(string movie)
    //    {
    //        MovieName = movie;
    //        Type = TicketType.Standard;
    //        Seat = new Seat('A', 1);
    //        Price = 50;
    //    }

    //    public double CalcTotal(double taxPercent)
    //    {
    //        return Price + (Price * taxPercent / 100);
    //    }

    //    public void ApplyDiscount(ref double discountAmount)
    //    {
    //        if (discountAmount > 0 && discountAmount <= Price)
    //        {
    //            Price -= discountAmount;
    //            discountAmount = 0;
    //        }
    //    }

    //    public void PrintTicket(double tax)
    //    {
    //        Console.WriteLine("===== Ticket Info =====");
    //        Console.WriteLine($"Movie    : {MovieName}");
    //        Console.WriteLine($"Type     : {Type}");
    //        Console.WriteLine($"Seat     : {Seat}");
    //        Console.WriteLine($"Price    : {Price:F2}");
    //        Console.WriteLine($"Total ({tax}% tax) : {CalcTotal(tax):F2}");
    //    }
    //}



    #endregion


}
