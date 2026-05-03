using CustomerMicroServicesProject.Application.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using PolicyMicroService.Application.DTOs;
using PolicyMicroService.Application.Interfaces;
using PolicyMicroService.Domain.Models;



    [EnableRateLimiting("fixed")]
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/policytype")]
    public class PolicyTypeController : ControllerBase
    {
        IPolicyTypeService service;

        public PolicyTypeController(IPolicyTypeService service)
        {
            this.service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] PaginationParams dto)
        {
            try
            {
                var result = await service.GetAllPolicyTypesAsync(dto);
                return Ok(ApiResponse<List<PolicyType>>.SuccessResponse(result, "Policy types fetched successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<string>.ErrorResponse(ex.Message));
            }
        }

        [HttpGet("{policyTypeId}")]
        public async Task<IActionResult> GetById(int policyTypeId)
        {
            try
            {
                var result = await service.GetPolicyTypeByIdAsync(policyTypeId);

                if (result == null)
                    return NotFound(ApiResponse<string>.ErrorResponse("PolicyType not found"));

                return Ok(ApiResponse<PolicyType>.SuccessResponse(result, "Policy type fetched successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<string>.ErrorResponse(ex.Message));
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddPolicyType([FromBody] CreatePolicyTypeDto dto)
        {
            try
            {
                await service.AddPolicyTypeAsync(dto);
                return Ok(ApiResponse<string>.SuccessResponse(null, "PolicyType added successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<string>.ErrorResponse(ex.Message));
            }
        }

        [HttpPut("{policyTypeId}")]
        public async Task<IActionResult> UpdatePolicyType(int policyTypeId, [FromBody] UpdatePolicyTypeDto dto)
        {
            try
            {
                await service.UpdatePolicyTypeAsync(policyTypeId, dto);
                return Ok(ApiResponse<string>.SuccessResponse(null, "PolicyType updated successfully"));
            }
            catch (Exception ex)
            {
                return NotFound(ApiResponse<string>.ErrorResponse(ex.Message));
            }
        }

        [HttpDelete("{policyTypeId}")]
        public async Task<IActionResult> DeletePolicyType(int policyTypeId)
        {
            try
            {
                await service.DeletePolicyTypeAsync(policyTypeId);
                return Ok(ApiResponse<string>.SuccessResponse(null, "PolicyType deleted successfully"));
            }
            catch (Exception ex)
            {
                return NotFound(ApiResponse<string>.ErrorResponse(ex.Message));
            }
        }
    }
