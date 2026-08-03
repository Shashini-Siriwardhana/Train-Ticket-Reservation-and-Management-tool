using Microsoft.EntityFrameworkCore;
using TrainTicket.BookingApi.Models;

namespace TrainTicket.BookingApi.Data
{
  public class BookingDbContext :DbContext
  {
    public BookingDbContext(DbContextOptions<BookingDbContext> options)
        : base(options)
    {
    }

    public DbSet<Booking> Bookings => Set<Booking>();
  }
}
