using Ehgezly.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ehgezly.Application.DTOs.Court
{
    public class CreateCourtDto
    {
        public string Name { get; set; }
        public CourtType CourtType { get; set; }
        public decimal PricePerHour { get; set; }
        public decimal? PeakPricePerHour { get; set; }
    }
}
