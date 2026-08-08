using Login.Application.Contracts;
using Login.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Login.Persistence.Services;

public class RoleService : IRoleService
{

    private readonly AppDbContext appDbContext;

    public RoleService(AppDbContext _appDbContext)
    {
        appDbContext = _appDbContext;
    }

    public async Task<IReadOnlyList<RoleDto>> GetActiveRolesAsync(CancellationToken cancellationToken = default)
    {
        var rolesDto = await appDbContext.Roles
            .AsNoTracking()
            .Where(r => r.IsActive)
            .OrderBy(r => r.Name)
            .Select(r => new RoleDto(r.Id, r.Name, r.Description))
            .ToListAsync(cancellationToken);

        return rolesDto;
    }
}