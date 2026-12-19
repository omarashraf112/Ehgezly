using Ehgezly.Application.Interfaces.Irepo;
using Ehgezly.Domain.Models;
using Ehgezly.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;


namespace Ehgezly.Infrastructure.Repositories
{
    public class BranchRepository : GenericRepositort<Branch>, IbranchRepository
    {
        public BranchRepository(ApplicationDBContext context) : base(context)
        {

        }
        public async Task<Branch> GetBranchByIdWithCourtsAsync(Guid id)
        {
            var Branchwithcourts = await _context.Branches
                 .Include(b => b.Courts)
                 .FirstOrDefaultAsync(b => b.Id == id);
            return Branchwithcourts;
        }
        public async Task<IEnumerable<Branch>> GetNearbyAsync(double lat, double lng, double radiusKm)
        {
            var latDelta = radiusKm / 111.0;
            var lngDelta = radiusKm / (111.0 * Math.Max(Math.Cos(lat * Math.PI / 180), 0.01));

            var minLat = (double)(lat - latDelta);
            var maxLat = (double)(lat + latDelta);
            var minLng = (double)(lng - lngDelta);
            var maxLng = (double)(lng + lngDelta);


            return await _dbSet
                .AsNoTracking()
                .Where(b => b.IsActive
                         && b.Latitude >= minLat && b.Latitude <= maxLat
                         && b.Longitude >= minLng && b.Longitude <= maxLng)
                .ToListAsync();

        }
    }
}
