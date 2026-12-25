using Ehgezly.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ehgezly.Application.Interfaces.Iserv
{
    public interface ICurrentuser
    {
        public string? UserId { get; }
    }
}
