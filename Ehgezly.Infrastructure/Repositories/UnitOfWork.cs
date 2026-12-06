using System;
using System.Collections.Generic;
using System.Text;
using Ehgezly.Application.Interfaces.Irepo;
using Ehgezly.Domain.Models;
using Ehgezly.Infrastructure.Data;

namespace Ehgezly.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDBContext _context;
        public IGenericRepository<Branch> BranchRepository { get; private set; }
        public IGenericRepository<Court> CourtRepository { get; private set; }
        public IGenericRepository<Payment> PaymentRepository { get; private set; }
        public IGenericRepository<Review> ReviewRepository { get; private set; }
        public IBookingRepository BookingRepository { get; private set; }
        public UnitOfWork(IGenericRepository<Branch> branchRepository,
                        IGenericRepository<Court> courtRepository,
                        IGenericRepository<Payment> paymentRepository,
                        IGenericRepository<Review> reviewRepository,
                        IBookingRepository bookingRepository,
                        ApplicationDBContext context)
        {
            BranchRepository = branchRepository;
            CourtRepository = courtRepository;
            PaymentRepository = paymentRepository;
            ReviewRepository = reviewRepository;
            BookingRepository = bookingRepository;
            this._context = context;
        }
        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
