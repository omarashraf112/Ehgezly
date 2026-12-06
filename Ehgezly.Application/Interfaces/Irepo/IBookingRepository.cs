using Ehgezly.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ehgezly.Application.Interfaces.Irepo
{
    public interface IBookingRepository : IGenericRepository<Booking>
    {
       Task<bool> HasOverLapAsync(Guid serviceId, DateTime startTime, DateTime endTime);
        Task<List<Booking>> GetByCourtAndDateAsync(Guid courtId, DateTime date);

    }
}
