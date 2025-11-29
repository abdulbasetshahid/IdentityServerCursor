using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using IdentityServer.Application.DTOs.Permissions;
using IdentityServer.Application.Mappings;
using IdentityServer.Domain.Interfaces;

namespace IdentityServer.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class PermissionsController : ControllerBase
{
    private readonly IPermissionRepository _permissionRepository;
    private readonly ILogger<PermissionsController> _logger;

    public PermissionsController(
        IPermissionRepository permissionRepository,
        ILogger<PermissionsController> logger)
    {
        _permissionRepository = permissionRepository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PermissionResponse>>> GetPermissions()
    {
        try
        {
            var permissions = await _permissionRepository.GetAllAsync();
            return Ok(permissions.Select(p => p.ToPermissionResponse()));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting permissions");
            return StatusCode(500, new { message = "An error occurred retrieving permissions" });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PermissionResponse>> GetPermission(Guid id)
    {
        try
        {
            var permission = await _permissionRepository.GetByIdAsync(id);
            if (permission == null)
            {
                return NotFound(new { message = "Permission not found" });
            }

            return Ok(permission.ToPermissionResponse());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting permission {PermissionId}", id);
            return StatusCode(500, new { message = "An error occurred retrieving the permission" });
        }
    }

    [HttpPost]
    public async Task<ActionResult<PermissionResponse>> CreatePermission([FromBody] CreatePermissionRequest request)
    {
        try
        {
            var existingPermission = await _permissionRepository.GetByNameAsync(request.Name);
            if (existingPermission != null)
            {
                return Conflict(new { message = "Permission with this name already exists" });
            }

            var permission = new Domain.Entities.Permission
            {
                Name = request.Name,
                Description = request.Description,
                Resource = request.Resource,
                Action = request.Action,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var createdPermission = await _permissionRepository.CreateAsync(permission);
            return CreatedAtAction(nameof(GetPermission), new { id = createdPermission.Id }, 
                createdPermission.ToPermissionResponse());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating permission");
            return StatusCode(500, new { message = "An error occurred creating the permission" });
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<PermissionResponse>> UpdatePermission(Guid id, [FromBody] UpdatePermissionRequest request)
    {
        try
        {
            var permission = await _permissionRepository.GetByIdAsync(id);
            if (permission == null)
            {
                return NotFound(new { message = "Permission not found" });
            }

            permission.Description = request.Description;
            permission.IsActive = request.IsActive;
            permission.UpdatedAt = DateTime.UtcNow;

            await _permissionRepository.UpdateAsync(permission);
            return Ok(permission.ToPermissionResponse());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating permission {PermissionId}", id);
            return StatusCode(500, new { message = "An error occurred updating the permission" });
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeletePermission(Guid id)
    {
        try
        {
            await _permissionRepository.DeleteAsync(id);
            return Ok(new { message = "Permission deleted successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting permission {PermissionId}", id);
            return StatusCode(500, new { message = "An error occurred deleting the permission" });
        }
    }
}

