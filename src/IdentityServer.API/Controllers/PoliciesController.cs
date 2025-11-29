using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using IdentityServer.Application.DTOs.Policies;
using IdentityServer.Application.Mappings;
using IdentityServer.Domain.Interfaces;

namespace IdentityServer.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class PoliciesController : ControllerBase
{
    private readonly IPolicyRepository _policyRepository;
    private readonly ILogger<PoliciesController> _logger;

    public PoliciesController(
        IPolicyRepository policyRepository,
        ILogger<PoliciesController> logger)
    {
        _policyRepository = policyRepository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PolicyResponse>>> GetPolicies()
    {
        try
        {
            var policies = await _policyRepository.GetAllAsync();
            var policyResponses = policies.Select(p => p.ToPolicyResponse(
                p.PolicyRoles.Select(pr => pr.RoleId)
            ));

            return Ok(policyResponses);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting policies");
            return StatusCode(500, new { message = "An error occurred retrieving policies" });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PolicyResponse>> GetPolicy(Guid id)
    {
        try
        {
            var policy = await _policyRepository.GetByIdAsync(id);
            if (policy == null)
            {
                return NotFound(new { message = "Policy not found" });
            }

            return Ok(policy.ToPolicyResponse(policy.PolicyRoles.Select(pr => pr.RoleId)));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting policy {PolicyId}", id);
            return StatusCode(500, new { message = "An error occurred retrieving the policy" });
        }
    }

    [HttpPost]
    public async Task<ActionResult<PolicyResponse>> CreatePolicy([FromBody] CreatePolicyRequest request)
    {
        try
        {
            var existingPolicy = await _policyRepository.GetByNameAsync(request.Name);
            if (existingPolicy != null)
            {
                return Conflict(new { message = "Policy with this name already exists" });
            }

            var policy = new Domain.Entities.Policy
            {
                Name = request.Name,
                Description = request.Description,
                Resource = request.Resource,
                Action = request.Action,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var createdPolicy = await _policyRepository.CreateAsync(policy);
            return CreatedAtAction(nameof(GetPolicy), new { id = createdPolicy.Id }, 
                createdPolicy.ToPolicyResponse(Enumerable.Empty<string>()));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating policy");
            return StatusCode(500, new { message = "An error occurred creating the policy" });
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<PolicyResponse>> UpdatePolicy(Guid id, [FromBody] UpdatePolicyRequest request)
    {
        try
        {
            var policy = await _policyRepository.GetByIdAsync(id);
            if (policy == null)
            {
                return NotFound(new { message = "Policy not found" });
            }

            policy.Description = request.Description;
            policy.IsActive = request.IsActive;
            policy.UpdatedAt = DateTime.UtcNow;

            await _policyRepository.UpdateAsync(policy);
            return Ok(policy.ToPolicyResponse(policy.PolicyRoles.Select(pr => pr.RoleId)));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating policy {PolicyId}", id);
            return StatusCode(500, new { message = "An error occurred updating the policy" });
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeletePolicy(Guid id)
    {
        try
        {
            await _policyRepository.DeleteAsync(id);
            return Ok(new { message = "Policy deleted successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting policy {PolicyId}", id);
            return StatusCode(500, new { message = "An error occurred deleting the policy" });
        }
    }

    [HttpPost("{id}/roles")]
    public async Task<ActionResult> AssignRoles(Guid id, [FromBody] AssignRolesRequest request)
    {
        try
        {
            var policy = await _policyRepository.GetByIdAsync(id);
            if (policy == null)
            {
                return NotFound(new { message = "Policy not found" });
            }

            // This would require a service to handle the many-to-many relationship
            // For now, return a placeholder response
            return Ok(new { message = "Role assignment will be implemented with a service" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error assigning roles to policy {PolicyId}", id);
            return StatusCode(500, new { message = "An error occurred assigning roles" });
        }
    }
}

