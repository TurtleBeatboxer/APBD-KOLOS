using Kolosium.Data;
using Kolosium.DTOs;
using Kolosium.Exception;
using Kolosium.Models;
using Microsoft.EntityFrameworkCore;

namespace Kolosium.Services;

public class DbService(AppDbContext db) : IDbService
{
    public async Task<GetCustomerDto> GetPurchasesForCustomerAsync(int id)
    {
        var customerDTO = await db.Customers
            .Where(c => c.CustomerId == id)
            .Select(c => new GetCustomerDto
            {
                FirstName = c.FirstName,
                LastName = c.LastName,
                PhoneNumber = c.PhoneNumber,
                Purchases = c.PurchasedTickets.Select(pt => new GetPurchaseDto
                {
                    Date = pt.PurchaseDate,
                    Price = pt.TicketConcert.Price,
                    Ticket = new GetTicketDto
                    {
                        Serial = pt.TicketConcert.Ticket.SerialNumber,
                        SeatNumber = pt.TicketConcert.Ticket.SeatNumber,
                    },
                    Concert = new GetConcertDto
                    {
                        Name = pt.TicketConcert.Concert.Name,
                        Date = pt.TicketConcert.Concert.Date,
                    }
                }),
            }).FirstOrDefaultAsync();
        if (customerDTO is null)
            throw new DoesNotExistsException("Client with provied id not found");
        return customerDTO ;
    }

    public async Task CreateCustomerAsync(CreateCustomerDto customerDto)
    {
        if (customerDto.Purchases.Count > 5)
        {
            throw new MaxFivePurchasesException("no more than 5 purchases per client");
        }
        if (await db.Customers.AnyAsync(c => c.CustomerId == customerDto.Id))
        {
            throw new ClientIsMadeAlready("Client with provided id already exists");
        }

        var customer = new Customer
        {
            FirstName = customerDto.FirstName,
            LastName = customerDto.LastName,
            PhoneNumber = customerDto.PhoneNumber,
        };
        var random = new Random();
        foreach (var purchase in customerDto.Purchases)
        {
            var concert = await db.Concerts.FirstOrDefaultAsync(c => c.Name == purchase.ConcertName);
            if (concert is null)
            {
                throw new DoesNotExistsException("No concert with provided name");
            }
            var ticket = new Ticket
            {
                SerialNumber = random.Next(1000000, 9999999).ToString(),
                SeatNumber = purchase.SeatNumber,
            };
            var ticketConcert = new TicketConcert
            {
                Ticket = ticket,
                Concert = concert,
                Price = purchase.Price
            };
            var purchasedTicket = new PurchasedTicket
            {
                TicketConcert = ticketConcert,
                Customer = customer,
                PurchaseDate = DateTime.UtcNow,
            };
            customer.PurchasedTickets.Add(purchasedTicket);
        }

        await db.Customers.AddAsync(customer);
        await db.SaveChangesAsync();
    }
}