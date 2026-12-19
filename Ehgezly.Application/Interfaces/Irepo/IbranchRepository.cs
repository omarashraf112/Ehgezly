using Ehgezly.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ehgezly.Application.Interfaces.Irepo
{
    public interface IbranchRepository : IGenericRepository<Branch>
    {
        Task<Branch> GetBranchByIdWithCourtsAsync(Guid id);
        Task<IEnumerable<Branch>> GetNearbyAsync(double lat, double lng, double radiusKm);
    }
}
