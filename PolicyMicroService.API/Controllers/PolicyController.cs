using CustomerMicroServicesProject.Application.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using PolicyMicroService.Application.DTOs;
using PolicyMicroService.Application.Interfaces;
using PolicyMicroService.Domain.Models;
namespace PolicyMicroService.API.Controllers.V1
{
    [EnableRateLimiting("fixed")]
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/policy")]
    public class PolicyController : ControllerBase
    {
        IPolicyService service;

        public PolicyController(IPolicyService service)
        {
            this.service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] PaginationParams dto)
        {
            try
            {
                var result = await service.GetAllPoliciesAsync(dto);
                return Ok(ApiResponse<List<PolicyWithCustomerDTO>>.SuccessResponse(result, "Policies fetched successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<string>.ErrorResponse(ex.Message));
            }
        }

        [HttpGet("{policyId}")]
        public async Task<IActionResult> GetById(int policyId)
        {
            try
            {
                var result = await service.GetPolicyByIdAsync(policyId);
                return Ok(ApiResponse<PolicyWithCustomerDTO>.SuccessResponse(result, "Policy fetched successfully"));
            }
            catch (Exception ex)
            {
                return NotFound(ApiResponse<string>.ErrorResponse(ex.Message));
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddPolicy([FromBody] CreatePolicyDto dto)
        {
            try
            {
                await service.AddPolicyAsync(dto);
                return Ok(ApiResponse<string>.SuccessResponse(null, "Policy added successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<string>.ErrorResponse(ex.Message));
            }
        }

        [HttpPut("{policyId}")]
        public async Task<IActionResult> UpdatePolicy(int policyId, [FromBody] UpdatePolicyDto dto)
        {
            try
            {
                await service.UpdatePolicyAsync(policyId, dto);
                return Ok(ApiResponse<string>.SuccessResponse(null, "Policy updated successfully"));
            }
            catch (Exception ex)
            {
                return NotFound(ApiResponse<string>.ErrorResponse(ex.Message));
            }
        }

        [HttpDelete("{policyId}")]
        public async Task<IActionResult> DeletePolicy(int policyId, [FromQuery] string deletedBy)
        {
            try
            {
                await service.DeletePolicyAsync(policyId, deletedBy);
                return Ok(ApiResponse<string>.SuccessResponse(null, "Policy deleted successfully"));
            }
            catch (Exception ex)
            {
                return NotFound(ApiResponse<string>.ErrorResponse(ex.Message));
            }
        }

        [HttpGet("{customerId}/policies")]
        public async Task<IActionResult> GetPoliciesByCustomer(int customerId)
        {
            try
            {
                var result = await service.GetPoliciesByCustomerIdAsync(customerId);
                return Ok(ApiResponse<List<Policy>>.SuccessResponse(result, "Customer policies fetched successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<string>.ErrorResponse(ex.Message));
            }
        }
    }
}