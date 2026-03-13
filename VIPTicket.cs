using System;

public class VIPTicket : Ticket
{
    public bool LoungeAccess { get; set; }
    public decimal ServiceFee { get; } = 50m;

    public VIPTicket(string movieName, decimal price, bool loungeAccess)
        : base(movieName, price)
    {
        LoungeAccess = loungeAccess;
    }

    public decimal TotalVIPPrice
    {
        get { return Price + ServiceFee; }
    }

    public decimal TotalVIPPriceAfterTax
    {
        get { return TotalVIPPrice * 1.14m; }
    }

    public override string ToString()
    {
        return $"Ticket ID: {TicketId}, Movie: {MovieName}, Base Price: {Price:C}, Service Fee: {ServiceFee:C}, " +
               $"Total Price: {TotalVIPPrice:C}, Total After Tax: {TotalVIPPriceAfterTax:C}, " +
               $"Type: VIP, Lounge Access: {LoungeAccess}";
    }
}