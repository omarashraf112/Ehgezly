using Ehgezly.Application.DTOs.Branch;
using Ehgezly.Application.Interfaces.Irepo;
using Ehgezly.Application.Interfaces.Iserv;
using Ehgezly.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ehgezly.Application.Services
{
    public class BranchService : IBranchService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentuser _currentUser;
        public BranchService(IUnitOfWork unitOfWork , ICurrentuser currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }
        public async Task<BranchResponseDto> CreateBranchAsync(CreateDTO branchDto)
        {
            var userId = _currentUser.UserId ?? throw new UnauthorizedAccessException("User not authenticated.");
            var branch = new Branch
            {
                Id = Guid.NewGuid(),
                Name = branchDto.Name,
                Address = branchDto.Address,
                City = branchDto.City,
                PhoneNumber = branchDto.PhoneNumber,
                Email = branchDto.Email,
                Latitude = (double)branchDto.Latitude,
                Longitude = (double)branchDto.Longitude,
                OpeningTime = branchDto.OpeningTime,
                ClosingTime = branchDto.ClosingTime,
                IsActive = true,
                ManagerId = userId
            }; 
            await _unitOfWork.BranchRepository.AddAsync(branch);
            await _unitOfWork.CompleteAsync();
            
            return new BranchResponseDto
            {
                Id = branch.Id,
                Name = branch.Name,
                Address = branch.Address,
                City = branch.City,
                PhoneNumber = branch.PhoneNumber,
                Email = branch.Email,
                Latitude =(decimal) branch.Latitude,
                Longitude =(decimal) branch.Longitude,
                OpeningTime = branch.OpeningTime,
                ClosingTime = branch.ClosingTime,
                IsActive = branch.IsActive,
                
            };
        }
        public async Task<BranchResponseDto> UpdateBranchAsync(Guid branchId, UpdateBranchDto branchDto)
        {
            var branch = await _unitOfWork.BranchRepository.GetByIdAsync(branchId);
            var userId = _currentUser.UserId ?? throw new UnauthorizedAccessException("User not authenticated.");
            if (branch == null&& userId != branch.ManagerId)
            {
                throw new KeyNotFoundException($"Branch with ID {branchId} not found.");
            }
            branch.Name = branchDto.Name;
            branch.Address = branchDto.Address;
            branch.City = branchDto.City;
            branch.PhoneNumber = branchDto.PhoneNumber;
            branch.Email = branchDto.Email;
            branch.Latitude = (double)branchDto.Latitude;
            branch.Longitude = (double)branchDto.Longitude;
            branch.OpeningTime = branchDto.OpeningTime;
            branch.ClosingTime = branchDto.ClosingTime;
            _unitOfWork.BranchRepository.Update(branch);
            await _unitOfWork.CompleteAsync();
            return new BranchResponseDto
            {
                Id = branch.Id,
                Name = branch.Name,
                Address = branch.Address,
                City = branch.City,
                PhoneNumber = branch.PhoneNumber,
                Email = branch.Email,
                Latitude = (decimal)branch.Latitude,
                Longitude = (decimal)branch.Longitude,
                OpeningTime = branch.OpeningTime,
                ClosingTime = branch.ClosingTime,
                IsActive = branch.IsActive
            };
        }
    }
}




