using System;

public class Ticket
{
    private static int totalTickets = 0;
    private decimal price;

    public string MovieName { get; set; }

    public decimal Price
    {
        get { return price; }
        set
        {
            if (value <= 0)
                throw new ArgumentException("Price must be greater than 0.");
            price = value;
        }
    }

    public int TicketId { get; }

    public virtual decimal PriceAfterTax
    {
        get { return Price * 1.14m; }
    }

    public Ticket(string movieName, decimal price)
    {
        MovieName = movieName;
        Price = price;

        totalTickets++;
        TicketId = totalTickets;
    }

    public static int GetTotalTickets()
    {
        return totalTickets;
    }

    public override string ToString()
    {
        return $"Ticket ID: {TicketId}, Movie: {MovieName}, Price: {Price:C}, Price After Tax: {PriceAfterTax:C}";
    }
}

