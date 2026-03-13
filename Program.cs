class Program
{
    static void Main(string[] args)
    {
        // a. Create a Cinema and open it
        Cinema cinema = new Cinema("VOX Cinema");
        cinema.OpenCinema();

        // b. Create one of each ticket type and add them to the Cinema
        StandardTicket standard = new StandardTicket("Avengers: Endgame", 120m, "A12");
        VIPTicket vip = new VIPTicket("Inception", 200m, true);
        IMAXTicket imax = new IMAXTicket("Interstellar", 180m, true);

        cinema.AddTicket(standard);
        cinema.AddTicket(vip);
        cinema.AddTicket(imax);

        // c. Print all tickets
        cinema.PrintAllTickets();

        // d. Close the Cinema
        cinema.CloseCinema();
    }