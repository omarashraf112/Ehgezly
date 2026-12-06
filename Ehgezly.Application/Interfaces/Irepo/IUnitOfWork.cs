using Ehgezly.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ehgezly.Application.Interfaces.Irepo
{
    public interface IUnitOfWork 
    {
        IGenericRepository<Branch> BranchRepository { get; }
        IGenericRepository<Court> CourtRepository { get;  }
        IGenericRepository<Payment> PaymentRepository { get; }
        IGenericRepository<Review> ReviewRepository { get;  }
        IBookingRepository BookingRepository { get; }
        Task<int> CompleteAsync();
    }
}
