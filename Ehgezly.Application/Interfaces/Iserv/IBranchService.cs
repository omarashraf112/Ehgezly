using Ehgezly.Application.DTOs.Branch;
using Ehgezly.Application.Interfaces.Irepo;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ehgezly.Application.Interfaces.Iserv
{
    public interface IBranchService 
    {
        Task<BranchResponseDto> CreateBranchAsync(CreateDTO branchDto);
        Task<BranchResponseDto> UpdateBranchAsync(Guid branchId, UpdateBranchDto branchDto);
    }
}
