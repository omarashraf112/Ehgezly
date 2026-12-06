using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Ehgezly.Domain.Models
{
    public class Branch
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public TimeOnly OpeningTime { get; set; }
        public TimeOnly ClosingTime { get; set; }
        public DateOnly CreatedAt { get; set; }
        public bool IsActive { get; set; }
        [ForeignKey(nameof(Manager))]
        public string ManagerId { get; set; }
        public ApplicationUser Manager { get; set; }
        public ICollection<Court> Courts { get; set; } = new List<Court>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        
    }
}
