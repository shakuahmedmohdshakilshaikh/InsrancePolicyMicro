using CustomerMicroServicesProject.Application.DTOs;
using PolicyMicroService.Application.DTOs;
using PolicyMicroService.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PolicyMicroService.Application.Interfaces
{
    public interface IPolicyTypeService
    {
        Task AddPolicyTypeAsync(CreatePolicyTypeDto dto);
        Task<PolicyType> GetPolicyTypeByIdAsync(int policyTypeId);
        Task<List<PolicyType>> GetAllPolicyTypesAsync(PaginationParams dto);
        Task UpdatePolicyTypeAsync(int policyTypeId, UpdatePolicyTypeDto dto);
        Task DeletePolicyTypeAsync(int policyTypeId);
    }
}
