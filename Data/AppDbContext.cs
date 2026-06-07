using Kolosium.Models;
using Microsoft.EntityFrameworkCore;

namespace Kolosium.Data;

public class AppDbContext(DbContextOptions opts) : DbContext(opts)
{
    public DbSet<Customer> Customers { get; set; }
    public DbSet<PurchasedTicket> PurchasedTickets { get; set; }
    public DbSet<Concert> Concerts { get; set; }
    public DbSet<Ticket> Tickets { get; set; }
    public DbSet<TicketConcert> TicketConcerts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        
        modelBuilder.Entity<TicketConcert>(entity =>
        {
            entity.HasKey(e => e.TicketConcertId);
            
            entity.Property(e => e.Price)
                .HasColumnType("decimal(10,2)")
                .IsRequired();
            entity.HasData([
                new TicketConcert
                {
                    TicketConcertId = 1000,
                    ConcertId = 10000,
                    TicketId = 210,
                    Price = 48.4m
                },
                new TicketConcert
                {
                    TicketConcertId = 1001,
                    ConcertId = 9999,
                    TicketId = 211,
                    Price = 33.4m
                },
                new TicketConcert
                {
                    TicketConcertId = 1002,
                    ConcertId = 10000,
                    TicketId = 212,
                    Price = 30000
                }
            ]);
        });
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(100)
                .IsRequired(false);
            
            entity.Property(e => e.LastName)
                .HasMaxLength(100)
                .IsRequired();
            
            entity.Property(e => e.FirstName)
                .HasMaxLength(50)
                .IsRequired();

            entity.HasKey(e => e.CustomerId);

            entity.HasData([
                new Customer
                {
                    CustomerId = 50,
                    FirstName = "John",
                    LastName = "Doe",
                    PhoneNumber = null
                },               
                new Customer
                {
                    CustomerId = 51,
                    FirstName = "John1",
                    LastName = "Doe1",
                    PhoneNumber = null
                }
            ]);
        });
        modelBuilder.Entity<PurchasedTicket>(entity =>
        {
            
            entity.HasOne(e => e.Customer)
                .WithMany(tc => tc.PurchasedTickets)
                .HasForeignKey(e => e.CustomerId);
            
            entity.Property(e => e.PurchaseDate)
                .IsRequired();
            
            entity.HasOne(e => e.TicketConcert)
                .WithMany(tc => tc.PurchasedTickets)
                .HasForeignKey(e => e.TicketConcertId);
            
            entity.HasKey(e => new { e.TicketConcertId, e.CustomerId });
            entity.HasData([
                new PurchasedTicket
                {
                    CustomerId = 50,
                    TicketConcertId = 1000,
                    PurchaseDate = new DateTime(2300, 12, 12, 12, 12, 12),
                },
                new PurchasedTicket
                {
                    CustomerId = 50,
                    TicketConcertId = 1001,
                    PurchaseDate = new DateTime(2300, 12, 12, 12, 12, 12),
                }
            ]);
        });
        modelBuilder.Entity<Concert>(entity =>
        {
 
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsRequired();
            entity.HasIndex(e => e.Name);
            
            entity.HasMany(e => e.TicketConcerts)
                .WithOne(tc => tc.Concert)
                .HasForeignKey(tc => tc.ConcertId);
            
            entity.Property(e => e.Date)
                .IsRequired()
                .HasColumnType("datetime");
            
            entity.Property(e => e.AvailableTickets)
                .IsRequired();
            entity.HasKey(e => e.ConcertId);

            entity.HasData([
                new Concert
                {
                    ConcertId = 9999,
                    AvailableTickets = 2,
                    Date = new DateTime(2025,06,03,09,00,00),
                    Name = "Concert 1"
                },
                new Concert
                {
                    ConcertId = 10000,
                    Date = new DateTime(2025,06,10,09,00,00),
                    AvailableTickets = 2,
                    Name = "Concert 14"
                }
            ]);
        });
        modelBuilder.Entity<Ticket>(entity =>
        {
          
            
            entity.Property(e => e.SeatNumber)
                .IsRequired();

            entity.HasMany(e => e.TicketConcerts)
                .WithOne(e => e.Ticket)
                .HasForeignKey(e => e.TicketId);
            
            entity.Property(e => e.SerialNumber)
                .HasMaxLength(50)
                .IsRequired();
            
            
            entity.HasKey(e => e.TicketId);
            
            entity.HasData([
                new Ticket
                {
                    TicketId = 210,
                    SeatNumber = 330,
                    SerialNumber = "TK2027/S4831/133"
                },
                new Ticket
                {
                    TicketId = 211,
                    SeatNumber = 124,
                    SerialNumber = "TK2034/S4531/12"
                },
                new Ticket
                {
                    TicketId = 212,
                    SeatNumber = 125,
                    SerialNumber = "SerialNumber3"
                }]);
        });
        
    }
}