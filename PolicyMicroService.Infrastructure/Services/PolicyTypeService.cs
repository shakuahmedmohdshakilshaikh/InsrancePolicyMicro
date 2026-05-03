using AutoMapper;
using CustomerMicroServicesProject.Application.DTOs;
using Microsoft.EntityFrameworkCore;
using PolicyMicroService.Application.DTOs;
using PolicyMicroService.Application.Interfaces;

using PolicyMicroService.Domain.Models;
using PolicyMicroService.Infrastructure.Data;

namespace PolicyMicroService.Infrastructure.Services
{
    public class PolicyTypeService : IPolicyTypeService
    {
        ApplicationDbContext db;
        IMapper mapper;

        public PolicyTypeService(ApplicationDbContext db, IMapper mapper)
        {
            this.db = db;
            this.mapper = mapper;
        }

        public async Task AddPolicyTypeAsync(CreatePolicyTypeDto dto)
        {
            var data = mapper.Map<PolicyType>(dto);
            await db.PolicyTypes.AddAsync(data);
            await db.SaveChangesAsync();
        }

        public async Task<PolicyType> GetPolicyTypeByIdAsync(int policyTypeId)
        {
            return await db.PolicyTypes.FindAsync(policyTypeId);
        }

        public async Task<List<PolicyType>> GetAllPolicyTypesAsync(PaginationParams dto)
        {
            return await db.PolicyTypes
                 .Skip((dto.PageNumber - 1) * dto.PageSize)
        .Take(dto.PageSize)
                .ToListAsync();
        }

        public async Task UpdatePolicyTypeAsync(int policyTypeId, UpdatePolicyTypeDto dto)
        {
            var data = await db.PolicyTypes.FindAsync(policyTypeId);

            if (data == null)
                throw new Exception("PolicyType not found");

            mapper.Map(dto, data);
            await db.SaveChangesAsync();
        }

        public async Task DeletePolicyTypeAsync(int policyTypeId)
        {
            var data = await db.PolicyTypes.FindAsync(policyTypeId);

            if (data == null)
                throw new Exception("PolicyType not found");

            db.PolicyTypes.Remove(data);
            await db.SaveChangesAsync();
        }
    }
}