using System;
using System.Collections.Generic;
using System.Text;

namespace Ehgezly.Application.DTOs.Branch
{
    public class BranchListItenDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
      
        public decimal DistanceKm { get; set; }
        public TimeOnly OpeningTime { get; set; }
        public TimeOnly ClosingTime { get; set; }
        
    }
}
