using Ehgezly.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Ehgezly.Domain.Models
{
    public class Court
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public CourtType Type { get; set; }
        public decimal PricePerHour { get; set; }
        public decimal PeakPricePerHour { get; set; }
        public bool IsActive { get; set; }
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        [ForeignKey(nameof(Branch))]
        public Guid BranchId { get; set; }
        public Branch Branch { get; set; }
    }
}
