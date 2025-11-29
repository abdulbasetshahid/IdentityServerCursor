using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using IdentityServer.Application.DTOs.Roles;
using IdentityServer.Application.Mappings;
using IdentityServer.Domain.Entities;
using IdentityServer.Domain.Interfaces;

namespace IdentityServer.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class RolesController : ControllerBase
{
    private readonly RoleManager<Role> _roleManager;
    private readonly IPermissionRepository _permissionRepository;
    private readonly ILogger<RolesController> _logger;

    public RolesController(
        RoleManager<Role> roleManager,
        IPermissionRepository permissionRepository,
        ILogger<RolesController> logger)
    {
        _roleManager = roleManager;
        _permissionRepository = permissionRepository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<RoleResponse>>> GetRoles()
    {
        try
        {
            var roles = _roleManager.Roles.Where(r => r.IsActive).ToList();
            var roleResponses = new List<RoleResponse>();

            foreach (var role in roles)
            {
                var permissions = await _permissionRepository.GetByRoleIdAsync(role.Id);
                roleResponses.Add(role.ToRoleResponse(permissions.Select(p => p.Id)));
            }

            return Ok(roleResponses);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting roles");
            return StatusCode(500, new { message = "An error occurred retrieving roles" });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<RoleResponse>> GetRole(string id)
    {
        try
        {
            var role = await _roleManager.FindByIdAsync(id);
            if (role == null)
            {
                return NotFound(new { message = "Role not found" });
            }

            var permissions = await _permissionRepository.GetByRoleIdAsync(role.Id);
            return Ok(role.ToRoleResponse(permissions.Select(p => p.Id)));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting role {RoleId}", id);
            return StatusCode(500, new { message = "An error occurred retrieving the role" });
        }
    }

    [HttpPost]
    public async Task<ActionResult<RoleResponse>> CreateRole([FromBody] CreateRoleRequest request)
    {
        try
        {
            var existingRole = await _roleManager.FindByNameAsync(request.Name);
            if (existingRole != null)
            {
                return Conflict(new { message = "Role with this name already exists" });
            }

            var role = new Role
            {
                Name = request.Name,
                Description = request.Description,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var result = await _roleManager.CreateAsync(role);
            if (!result.Succeeded)
            {
                return BadRequest(new { message = string.Join(", ", result.Errors.Select(e => e.Description)) });
            }

            return CreatedAtAction(nameof(GetRole), new { id = role.Id }, role.ToRoleResponse(Enumerable.Empty<Guid>()));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating role");
            return StatusCode(500, new { message = "An error occurred creating the role" });
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<RoleResponse>> UpdateRole(string id, [FromBody] UpdateRoleRequest request)
    {
        try
        {
            var role = await _roleManager.FindByIdAsync(id);
            if (role == null)
            {
                return NotFound(new { message = "Role not found" });
            }

            role.Description = request.Description;
            role.IsActive = request.IsActive;
            role.UpdatedAt = DateTime.UtcNow;

            var result = await _roleManager.UpdateAsync(role);
            if (!result.Succeeded)
            {
                return BadRequest(new { message = string.Join(", ", result.Errors.Select(e => e.Description)) });
            }

            var permissions = await _permissionRepository.GetByRoleIdAsync(role.Id);
            return Ok(role.ToRoleResponse(permissions.Select(p => p.Id)));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating role {RoleId}", id);
            return StatusCode(500, new { message = "An error occurred updating the role" });
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteRole(string id)
    {
        try
        {
            var role = await _roleManager.FindByIdAsync(id);
            if (role == null)
            {
                return NotFound(new { message = "Role not found" });
            }

            var result = await _roleManager.DeleteAsync(role);
            if (!result.Succeeded)
            {
                return BadRequest(new { message = string.Join(", ", result.Errors.Select(e => e.Description)) });
            }

            return Ok(new { message = "Role deleted successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting role {RoleId}", id);
            return StatusCode(500, new { message = "An error occurred deleting the role" });
        }
    }

    [HttpPost("{id}/permissions")]
    public async Task<ActionResult> AssignPermissions(string id, [FromBody] AssignPermissionsRequest request)
    {
        try
        {
            var role = await _roleManager.FindByIdAsync(id);
            if (role == null)
            {
                return NotFound(new { message = "Role not found" });
            }

            // This would require a service to handle the many-to-many relationship
            // For now, return a placeholder response
            return Ok(new { message = "Permissions assignment will be implemented with a service" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error assigning permissions to role {RoleId}", id);
            return StatusCode(500, new { message = "An error occurred assigning permissions" });
        }
    }
}

