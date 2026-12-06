using Ehgezly.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Ehgezly.Domain.Models
{
    public class Payment
    {
        public Guid Id { get; set; }
        public decimal Amount { get; set; }
        public DateOnly? PaymentDate { get; set; }
        public PaymentStatus Status { get; set; }
        public int OrderId { get; set; }
        public string PaymentMethod { get; set; }
        public string TransactionId { get; set; }
        public DateOnly CreatedAt { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
        [ForeignKey(nameof(Booking))]
        public Guid BookingId { get; set; }
        public Booking Booking { get; set; }
    }
}
