using Ehgezly.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ehgezly.Application.Interfaces.Iserv
{
    public interface ICurrentuser
    {
        Task<ApplicationUser?> GetCurrentUserAsync(Guid userId);
    }
}
