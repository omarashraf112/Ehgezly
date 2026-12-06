using Ehgezly.Application.Interfaces.Irepo;
using Ehgezly.Domain.Enums;
using Ehgezly.Domain.Models;
using Ehgezly.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ehgezly.Infrastructure.Repositories
{
    public class BookingRepository : GenericRepositort<Booking>, IBookingRepository
    {
        private readonly ApplicationDBContext _context;
        public BookingRepository(ApplicationDBContext context) : base(context)
        {
            this._context = context;
        }
        public async Task<bool> HasOverLapAsync(Guid serviceId, DateTime start, DateTime end)
        {
            return await _context.Bookings.AnyAsync(b =>
               b.CourtId == serviceId &&
               b.Status != BookingStatus.Cancelled &&
               start < b.EndTime &&
               end > b.StartTime);
        }
        public async Task<List<Booking>> GetByCourtAndDateAsync(Guid courtId, DateTime date)
        {
            var dayStart = date.Date;
            var dayEnd = dayStart.AddDays(1);

            return await _context.Bookings
                .AsNoTracking()
                .Where(b =>
                    b.CourtId == courtId &&
                    b.Status != BookingStatus.Cancelled &&
                    b.StartTime >= dayStart &&
                    b.StartTime < dayEnd)
                .OrderBy(b => b.StartTime)
                .ToListAsync();
        }

    }
}
