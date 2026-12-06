using System;
using System.Collections.Generic;
using System.Text;

namespace Ehgezly.Application.DTOs.Identity
{
    public class AuthResponseDto
    {
        public string Token { get; set; }
        public DateTime Expiration { get; set; }
        public string Role { get; set; }
    }
}
