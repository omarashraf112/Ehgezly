using Ehgezly.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Ehgezly.Domain.Models
{
    public class Booking
    {
        public Guid Id { get; set; }
       
        public DateOnly Date { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public BookingStatus Status { get; set; }
        public decimal TotalPrice { get; set; }
        [Timestamp]
        public byte[] RowVersion { get; set; }
        public DateOnly CreatedAt { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
        [ForeignKey(nameof(Client))]
        public string ClientId { get; set; }
        public ApplicationUser Client { get; set; }
        [ForeignKey(nameof(Court))]
        public Guid CourtId { get; set; }
        public Court Court { get; set; }
       
        public Payment Payment { get; set; }

    }
}
