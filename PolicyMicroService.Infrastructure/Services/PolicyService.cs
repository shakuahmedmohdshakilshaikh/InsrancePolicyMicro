using AutoMapper;
using CustomerMicroServicesProject.Application.DTOs;
using Microsoft.EntityFrameworkCore;
using PolicyMicroService.Application.DTOs;
using PolicyMicroService.Application.Interfaces;

using PolicyMicroService.Domain.Models;

using PolicyMicroService.Infrastructure.Data;

namespace PolicyMicroService.Infrastructure.Services
{
    public class PolicyService : IPolicyService
    {
        ApplicationDbContext db;
        IMapper mapper;
        CustomerClient client;
        PremiumClient premiumClient;


        public PolicyService(ApplicationDbContext db, IMapper mapper, CustomerClient client, PremiumClient premiumClient)
        {
            this.db = db;
            this.mapper = mapper;
            this.client = client;
            this.premiumClient = premiumClient;
        }

        public async Task AddPolicyAsync(CreatePolicyDto dto)
        {
            var data = mapper.Map<Policy>(dto);
            await db.Policies.AddAsync(data);
            await db.SaveChangesAsync();

            premiumClient.GenerateInstallments(new GeneratePremiumScheduleDTO
            {
                PolicyId = data.PolicyId,
                StartedDate = data.StartedDate,
                PremiumAmount = data.PremiumAmount,
                NumberOfInstallments = data.NumberOfInstallments
            });
        }

        public async Task<PolicyWithCustomerDTO> GetPolicyByIdAsync(int policyId)
        {
            // Step 1 — get policy from own DB
            var policy = await db.Policies
                .Where(p => p.PolicyId == policyId && p.IsDeleted == false)
                .Include(p => p.PolicyType)
                .FirstOrDefaultAsync();

            if (policy == null)
                throw new Exception("Policy not found");

            // Step 2 — call Customer Service (wrap if no async version)
            var customer = await Task.Run(() => client.GetByIdAsync(policy.CustomerId));

            // Step 3 — combine both
            var result = new PolicyWithCustomerDTO
            {
                PolicyId = policy.PolicyId,
                PolicyNumber = policy.PolicyNumber,
                PremiumAmount = policy.PremiumAmount,
                StartedDate = policy.StartedDate,
                EndedDate = policy.EndedDate,
                Status = policy.Status,
                MinAge = policy.MinAge,
                MaxAge = policy.MaxAge,
                PolicyTypeName = policy.PolicyType.PolicyTypeName,
                Customer = customer
            };

            return result;
        }

        public async Task<List<PolicyWithCustomerDTO>> GetAllPoliciesAsync(PaginationParams dto)
        {
            var policies = await db.Policies
       .Where(p => p.IsDeleted == false)
       .Include(p => p.PolicyType)
       .Skip((dto.PageNumber - 1) * dto.PageSize)
       .Take(dto.PageSize)
       .ToListAsync();

            var result = new List<PolicyWithCustomerDTO>();

            foreach (var policy in policies)
            {
                var customer = await client.GetByIdAsync(policy.CustomerId);

                result.Add(new PolicyWithCustomerDTO
                {
                    PolicyId = policy.PolicyId,
                    PolicyNumber = policy.PolicyNumber,
                    CustomerId = policy.CustomerId,

                    PolicyTypeId = policy.PolicyTypeId,
                    PolicyTypeName = policy.PolicyType?.PolicyTypeName,

                    PremiumAmount = policy.PremiumAmount,
                    NumberOfInstallments = policy.NumberOfInstallments,

                    StartedDate = policy.StartedDate,
                    EndedDate = policy.EndedDate,

                    Status = policy.Status,
                    MinAge = policy.MinAge,
                    MaxAge = policy.MaxAge,

                    Customer = customer
                });
            }

            return result;
        }

        public async Task UpdatePolicyAsync(int policyId, UpdatePolicyDto dto)
        {
            var data = await db.Policies.FindAsync(policyId);

            if (data == null)
                throw new Exception("Policy not found");

            mapper.Map(dto, data);
            await db.SaveChangesAsync();
        }

        public async Task DeletePolicyAsync(int policyId, string deletedBy)
        {
            var data = await db.Policies.FindAsync(policyId);

            if (data == null)
                throw new Exception("Policy not found");

            data.IsDeleted = true;
            data.DeletedAt = DateTime.UtcNow;
            data.DeletedBy = deletedBy;
            await db.SaveChangesAsync();
        }

        public async Task<List<Policy>> GetPoliciesByCustomerIdAsync(int customerId)
        {
            return await db.Policies
                .Where(p => p.CustomerId == customerId && p.IsDeleted == false)
                .Include(p => p.PolicyType)
                .ToListAsync();
        }
    }
}