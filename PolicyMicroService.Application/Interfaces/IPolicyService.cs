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
    public interface IPolicyService
    {
        Task AddPolicyAsync(CreatePolicyDto dto);
        Task<PolicyWithCustomerDTO> GetPolicyByIdAsync(int policyId);
        Task<List<PolicyWithCustomerDTO>> GetAllPoliciesAsync(PaginationParams dto);
        Task UpdatePolicyAsync(int policyId, UpdatePolicyDto dto);
        Task DeletePolicyAsync(int policyId, string deletedBy);
        Task<List<Policy>> GetPoliciesByCustomerIdAsync(int customerId);
    }
}
