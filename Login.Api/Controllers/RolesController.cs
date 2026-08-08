using Login.Application.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace Login.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RolesController : ControllerBase
{
    private readonly IRoleService roleService;

    public RolesController(IRoleService _roleService)
    {
        roleService = _roleService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<RoleDto>>> GetActiveRoles(CancellationToken cancellationToken)
    {
        var rolesDto = await roleService.GetActiveRolesAsync(cancellationToken);
        return Ok(rolesDto);
    }
}