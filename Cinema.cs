using System;

public class Cinema
{
    private Ticket[] tickets = new Ticket[20];
    private Projector projector;

    public string CinemaName { get; set; }

    public Cinema(string cinemaName)
    {
        CinemaName = cinemaName;
        projector = new Projector();
    }

    public void AddTicket(Ticket t)
    {
        for (int i = 0; i < tickets.Length; i++)
        {
            if (tickets[i] == null)
            {
                tickets[i] = t;
                Console.WriteLine("Ticket added successfully.");
                return;
            }
        }

        Console.WriteLine("Cinema is full. Cannot add more tickets.");
    }

    public void PrintAllTickets()
    {
        Console.WriteLine($"\nTickets in Cinema: {CinemaName}");
        Console.WriteLine("--------------------------------------");

        for (int i = 0; i < tickets.Length; i++)
        {
            if (tickets[i] != null)
            {
                Console.WriteLine(tickets[i]);
            }
        }

        Console.WriteLine("--------------------------------------");
        Console.WriteLine($"Total Tickets Created: {Ticket.GetTotalTickets()}");
    }

    public void OpenCinema()
    {
        Console.WriteLine($"\nCinema '{CinemaName}' is opening...");
        projector.Start();
    }

    public void CloseCinema()
    {
        Console.WriteLine($"\nCinema '{CinemaName}' is closing...");
        projector.Stop();
    }
}
